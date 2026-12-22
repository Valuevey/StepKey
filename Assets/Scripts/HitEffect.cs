using UnityEngine;

public class HitEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer core;
    [SerializeField] private SpriteRenderer halo;
    [SerializeField] private ParticleSystem sparks;
    [SerializeField, Min(0.01f)] private float effectDuration = 0.25f;
    [SerializeField] private Color perfectColor = new Color(0.55f, 0.9f, 1f, 1f);
    [SerializeField] private Color goodColor = new Color(1f, 0.85f, 0.15f, 1f);
    [SerializeField, Min(0f)] private float perfectScale = 1.4f;
    [SerializeField, Min(0f)] private float goodScale = 1f;
    [SerializeField, Min(0f)] private float startScale = 0.6f;
    [SerializeField, Min(0f)] private float endScale = 1.8f;
    [SerializeField, Min(0f)] private float haloScale = 1.2f;
    [SerializeField, Range(0f, 1f)] private float haloAlpha = 0.5f;
    [SerializeField, Min(0)] private int perfectSparkCount = 20;
    [SerializeField, Min(0)] private int goodSparkCount = 10;
    [SerializeField, Min(0f)] private float sparkSpeed = 4f;

    private Color effectColor;
    private Color coreColor;
    private float scaleMultiplier;
    private float elapsedTime;
    private bool initialized;

    public void Initialize(Sprite sprite, bool isPerfect)
    {
        effectColor = isPerfect ? perfectColor : goodColor;
        coreColor = isPerfect ? Color.Lerp(effectColor, Color.white, 0.65f) : effectColor;
        scaleMultiplier = isPerfect ? perfectScale : goodScale;
        core.sprite = sprite;
        halo.sprite = sprite;
        // 자식의 미리보기 회전은 제거하고 루트의 Receptor 회전만 따른다.
        core.transform.localRotation = Quaternion.identity;
        halo.transform.localRotation = Quaternion.identity;
        core.enabled = true;
        halo.enabled = true;
        elapsedTime = 0f;
        initialized = true;
        ApplyVisuals(0f);

        // 프리팹의 표시 시간을 불꽃 수명에도 적용해 함께 사라지게 한다.
        sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        float duration = Mathf.Max(0.01f, effectDuration);
        var main = sparks.main;
        main.duration = duration;
        main.startLifetime = new ParticleSystem.MinMaxCurve(duration * 0.65f, duration);
        main.startColor = effectColor;
        main.startSpeed = new ParticleSystem.MinMaxCurve(sparkSpeed * 0.5f, sparkSpeed * scaleMultiplier);
        int count = Mathf.Clamp(isPerfect ? perfectSparkCount : goodSparkCount, 0, short.MaxValue);
        var emission = sparks.emission;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
        sparks.Play(true);
    }

    private void Update()
    {
        if (!initialized)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / Mathf.Max(0.01f, effectDuration));
        ApplyVisuals(progress);
        if (progress >= 1f)
        {
            ClearVisuals();
            Destroy(gameObject);
        }
    }

    private void OnDisable()
    {
        ClearVisuals();
    }

    private void ClearVisuals()
    {
        initialized = false;
        if (core != null) core.enabled = false;
        if (halo != null) halo.enabled = false;
        // 삭제가 완료되기 전에도 잔광과 살아 있는 불꽃이 남지 않게 비운다.
        if (sparks != null)
        {
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void ApplyVisuals(float progress)
    {
        float alpha = 1f - progress;
        float size = Mathf.Lerp(startScale, endScale, progress) * scaleMultiplier;
        core.transform.localScale = Vector3.one * size;
        halo.transform.localScale = Vector3.one * size * haloScale;
        // 중심은 빠르게 번쩍이고 바깥 잔광은 더 오래 남는다.
        core.color = new Color(coreColor.r, coreColor.g, coreColor.b, coreColor.a * alpha * alpha);
        halo.color = new Color(effectColor.r, effectColor.g, effectColor.b, effectColor.a * alpha * haloAlpha);
    }
}
