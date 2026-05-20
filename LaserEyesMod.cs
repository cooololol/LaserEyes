using MelonLoader;
using UnityEngine;
using BoneLib;
using BoneLib.BoneMenu;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

[assembly: MelonInfo(typeof(LaserEyes.LaserEyesMod), "LaserEyes", "1.0.0", "YourName", "https://github.com/yourname/lasereyes")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]
[assembly: MelonDependency("BoneLib")]

namespace LaserEyes
{
    public class LaserEyesMod : MelonMod
    {
        private GameObject laserObject;
        private LineRenderer lineRenderer;
        private bool modEnabled = true;
        private float maxDistance = 60f;
        private float laserWidth = 0.04f;
        private float damageAmount = 10f;
        private bool dealDamage = true;
        private Color laserColor = Color.red;
        private Transform headTransform;
        private int layerMask;
        private float tickTimer;
        private const float DAMAGE_TICK_RATE = 0.15f;
        private GameObject hitEffect;
        private static Page menuPage;
        private static FloatElement damageSlider;
        private static FloatElement widthSlider;
        private static FloatElement rangeSlider;

        public override void OnInitializeMelon()
        {
            layerMask = LayerMask.GetMask("Default", "Environment", "NPC", "EnemyColliders", "Player");
            SetupMenu();
            Hooking.OnPlayerReferencesFound += OnPlayerReady;
            MelonLogger.Msg("Laser Eyes initialized! Look out!");
        }

        private void SetupMenu()
        {
            menuPage = Page.Root.CreatePage("Laser Eyes", Color.red, 0, true);

            menuPage.CreateBool("Enabled", Color.green, modEnabled, new Action<bool>(value =>
            {
                modEnabled = value;
                if (laserObject != null)
                    laserObject.SetActive(value);
            }));

            damageSlider = menuPage.CreateFloat("Damage", Color.red, damageAmount, 0f, 100f, 1f, new Action<float>(value =>
            {
                damageAmount = value;
            }));

            menuPage.CreateBool("Deal Damage", Color.red, dealDamage, new Action<bool>(value =>
            {
                dealDamage = value;
            }));

            widthSlider = menuPage.CreateFloat("Beam Width", Color.cyan, laserWidth, 0.01f, 0.2f, 0.01f, new Action<float>(value =>
            {
                laserWidth = value;
                if (lineRenderer != null)
                {
                    lineRenderer.startWidth = laserWidth;
                    lineRenderer.endWidth = laserWidth;
                }
            }));

            rangeSlider = menuPage.CreateFloat("Range", Color.blue, maxDistance, 10f, 200f, 5f, new Action<float>(value =>
            {
                maxDistance = value;
            }));
        }

        private void OnPlayerReady()
        {
            try
            {
                headTransform = Player.Head;
                if (headTransform == null)
                {
                    MelonLogger.Error("Player.Head was null, trying fallback...");
                    headTransform = FindHeadFallback();
                    if (headTransform == null)
                    {
                        MelonLogger.Error("Could not find player head! Laser Eyes won't work.");
                        return;
                    }
                }

                laserObject = new GameObject("LaserEyes_Beam");
                laserObject.SetActive(modEnabled);

                lineRenderer = laserObject.AddComponent<LineRenderer>();
                lineRenderer.positionCount = 2;
                lineRenderer.startWidth = laserWidth;
                lineRenderer.endWidth = laserWidth;
                lineRenderer.startColor = laserColor;
                lineRenderer.endColor = laserColor;
                lineRenderer.material = CreateLaserMaterial();
                lineRenderer.textureMode = LineTextureMode.Stretch;

                hitEffect = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                hitEffect.name = "LaserEyes_Impact";
                hitEffect.transform.localScale = Vector3.one * 0.06f;
                var rend = hitEffect.GetComponent<MeshRenderer>();
                rend.material = CreateLaserMaterial();
                rend.material.color = Color.yellow;
                hitEffect.SetActive(false);
                GameObject.Destroy(hitEffect.GetComponent<Collider>());

                MelonLogger.Msg("Laser Eyes ready! Pew pew!");
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"Failed to setup laser: {ex.Message}");
            }
        }

        private Material CreateLaserMaterial()
        {
            var mat = new Material(Shader.Find("UniversalRenderPipeline/Unlit"));
            mat.color = laserColor;
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_DstBlend", 10f);
            mat.SetFloat("_SrcBlend", 5f);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            return mat;
        }

        private Transform FindHeadFallback()
        {
            Camera cam = Camera.main;
            if (cam != null) return cam.transform;

            var headObj = GameObject.Find("Head");
            if (headObj != null) return headObj.transform;

            var camObj = GameObject.Find("Camera");
            if (camObj != null) return camObj.transform;

            cam = GameObject.FindObjectOfType<Camera>();
            if (cam != null) return cam.transform;

            return null;
        }

        public override void OnUpdate()
        {
            if (!modEnabled || lineRenderer == null || headTransform == null)
            {
                if (hitEffect != null && hitEffect.activeSelf)
                    hitEffect.SetActive(false);
                return;
            }

            Vector3 origin = headTransform.position;
            Vector3 direction = headTransform.forward;

            Ray ray = new Ray(origin, direction);
            RaycastHit hit;
            Vector3 endPos = origin + direction * maxDistance;
            bool didHit = Physics.Raycast(ray, out hit, maxDistance, layerMask);

            if (didHit)
            {
                endPos = hit.point;

                if (dealDamage && damageAmount > 0f)
                {
                    tickTimer += Time.deltaTime;
                    if (tickTimer >= DAMAGE_TICK_RATE)
                    {
                        tickTimer = 0f;
                        ApplyDamage(hit.collider, damageAmount);
                    }
                }

                if (hitEffect != null)
                {
                    hitEffect.SetActive(true);
                    hitEffect.transform.position = hit.point;
                    hitEffect.transform.rotation = Quaternion.LookRotation(hit.normal);
                }
            }
            else
            {
                tickTimer = 0f;
                if (hitEffect != null && hitEffect.activeSelf)
                    hitEffect.SetActive(false);
            }

            lineRenderer.SetPosition(0, origin);
            lineRenderer.SetPosition(1, endPos);
        }

        private void ApplyDamage(Collider collider, float damage)
        {
            try
            {
                GameObject target = collider.gameObject;

                target.SendMessage("Damage", damage, SendMessageOptions.DontRequireReceiver);
                target.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

                var rb = target.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddForce(headTransform.forward * damage * 0.5f, ForceMode.Impulse);
                }
            }
            catch { }
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            if (laserObject == null && headTransform == null)
            {
                headTransform = Player.Head ?? FindHeadFallback();
            }
        }
    }
}
