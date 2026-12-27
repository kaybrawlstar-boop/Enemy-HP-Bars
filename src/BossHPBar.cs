namespace EnemyHPBar;

public class BossHPBar : MonoBehaviour {
	private GameObject bg_go;
	private GameObject fg_go;
	private GameObject ol_go;
	private CanvasRenderer bg_cr;
	private CanvasRenderer fg_cr;
	private CanvasRenderer ol_cr;

	private readonly float bossbgScale = EnemyHPBar.globalSettings.bossbgScale;
	private readonly float bossfgScale = EnemyHPBar.globalSettings.bossfgScale;
	private readonly float bossolScale = EnemyHPBar.globalSettings.bossolScale;

	private const float scaleFactor = 2f / 3f;

	public Image health_bar;
	private Text bossNameLabel;

	public float maxHP;

	public int position;
	public Vector2 screenScale;
	public HealthManager hm;
	public Vector2 objectPos;

	public void Awake() {
		Logger.LogDebug($@"Creating Boss HP Bar for {name}");

		bg_go = CanvasUtil.CreateImagePanel(EnemyHPBar.bossCanvas, EnemyHPBar.bossbg, new CanvasUtil.RectData(
			EnemyHPBar.bossbg.rect.size * bossbgScale * scaleFactor, new Vector2(0f, 24f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)));
		fg_go = CanvasUtil.CreateImagePanel(EnemyHPBar.bossCanvas, EnemyHPBar.bossfg, new CanvasUtil.RectData(
			EnemyHPBar.bossfg.rect.size * bossfgScale * scaleFactor, new Vector2(0f, 24f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)));
		ol_go = CanvasUtil.CreateImagePanel(EnemyHPBar.bossCanvas, EnemyHPBar.bossol, new CanvasUtil.RectData(
			EnemyHPBar.bossol.rect.size * bossolScale * scaleFactor, new Vector2(0f, 24f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f)));

		bg_cr = bg_go.GetComponent<CanvasRenderer>();
		fg_cr = fg_go.GetComponent<CanvasRenderer>();
		ol_cr = ol_go.GetComponent<CanvasRenderer>();

		objectPos = fg_go.transform.position;

		health_bar = fg_go.GetComponent<Image>();
		health_bar.type = Image.Type.Filled;
		health_bar.fillMethod = Image.FillMethod.Horizontal;
		health_bar.preserveAspect = false;

		GameObject nameObject = new("Boss Name", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		nameObject.transform.SetParent(fg_go.transform, false);
		bossNameLabel = nameObject.GetComponent<Text>();
		bossNameLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		bossNameLabel.fontSize = 18;
		bossNameLabel.fontStyle = FontStyle.Bold;
		bossNameLabel.alignment = TextAnchor.MiddleRight;
		bossNameLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
		bossNameLabel.verticalOverflow = VerticalWrapMode.Overflow;
		bossNameLabel.raycastTarget = false;
		string bossName = GetBossDisplayName(gameObject.name);
		bossNameLabel.text = bossName;

		RectTransform nameRect = nameObject.GetComponent<RectTransform>();
		nameRect.anchorMin = new Vector2(0f, 0.5f);
		nameRect.anchorMax = new Vector2(0f, 0.5f);
		nameRect.pivot = new Vector2(1f, 0.5f);
		nameRect.anchoredPosition = new Vector2(-8f, 0f);
		nameRect.sizeDelta = new Vector2(300f, 26f);

		bg_go.GetComponent<Image>().preserveAspect = false;
		ol_go.GetComponent<Image>().preserveAspect = false;

		hm = gameObject.GetComponent<HealthManager>();

		SetHPBarAlpha(0);

		maxHP = hm.hp;
		if (AnimJson.AnimExists("bossbg")) {
			bg_go.GetAddComponent<HPBarAnimationController>().Init(AnimJson.animDict["bossbg"]);
		}

		if (AnimJson.AnimExists("bossfg")) {
			fg_go.GetAddComponent<HPBarAnimationController>().Init(AnimJson.animDict["bossfg"]);
		}

		if (AnimJson.AnimExists("bossol")) {
			ol_go.GetAddComponent<HPBarAnimationController>().Init(AnimJson.animDict["bossol"]);
		}
	}

	private static string GetBossDisplayName(string objectName) {
		string bossName = (objectName ?? "").Replace("(Clone)", "").Trim();

		// Remove known spawner/source labels without changing real boss names.
		const string architectPrefix = "[Architect] ";
		if (bossName.StartsWith(architectPrefix, StringComparison.Ordinal)) {
			bossName = bossName.Substring(architectPrefix.Length);
		}

		const string enemyFightingSuffix = " [EnemyFighting Spawn]";
		if (bossName.EndsWith(enemyFightingSuffix, StringComparison.Ordinal)) {
			bossName = bossName.Substring(0, bossName.Length - enemyFightingSuffix.Length).TrimEnd();
		}

		// Architect appends an eight-character hexadecimal instance ID to spawned objects.
		int idStart = bossName.LastIndexOf(" (");
		if (idStart >= 0 && bossName.EndsWith(")", StringComparison.Ordinal)) {
			string instanceId = bossName.Substring(idStart + 2, bossName.Length - idStart - 3);
			bool isHexId = instanceId.Length == 8;
			for (int i = 0; i < instanceId.Length && isHexId; i++) {
				char c = instanceId[i];
				isHexId = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
			}
			if (isHexId) {
				bossName = bossName.Substring(0, idStart).TrimEnd();
			}
		}

		return bossName;
	}

	private void SetHPBarAlpha(float alpha) {
		if (alpha <= 0f) {
			_ = EnemyHPBar.ActiveBosses.Remove(gameObject);
		} else if (!EnemyHPBar.ActiveBosses.Contains(gameObject)) {
			EnemyHPBar.ActiveBosses.Add(gameObject);
		}

		bg_cr.SetAlpha(alpha);
		fg_cr.SetAlpha(alpha);
		ol_cr.SetAlpha(alpha);
		if (bossNameLabel != null) {
			bossNameLabel.color = new Color(1f, 1f, 1f, alpha);
		}
	}

	private void DestroyHPBar() {
		Destroy(fg_go);
		Destroy(bg_go);
		Destroy(ol_go);
		Destroy(health_bar);
	}

	private void MoveHPBar(Vector2 position) {
		fg_go.transform.position = position;
		bg_go.transform.position = position;
		ol_go.transform.position = position;
	}

#pragma warning disable IDE0051

	private void OnDestroy() {
		SetHPBarAlpha(0);
		DestroyHPBar();
		Logger.LogDebug($@"Destroyed enemy {gameObject.name}");
	}

	private void OnDisable() {
		SetHPBarAlpha(0);
		Logger.LogDebug($@"Disabled enemy {gameObject.name}");
	}

	private void FixedUpdate() {
		position = EnemyHPBar.ActiveBosses.IndexOf(gameObject) + 1;
		maxHP = Math.Max(maxHP, hm.hp);
		Logger.LogFine($@"Enemy {name}: currHP {hm.hp}, maxHP {maxHP}");

		health_bar.fillAmount = hm.hp / maxHP;
		if (health_bar.fillAmount < 1f && health_bar.fillAmount > 0f) {
			float alpha = GameManager.instance.gameState == GameState.PAUSED ? 0.5f : 1;
			SetHPBarAlpha(alpha);
		}

		if (gameObject.name == "New Game Object" && hm.hp <= 0) {
			Destroy(gameObject);
			Logger.LogDebug($@"Placeholder killed");
		}

		if (hm.hp <= 0f && !hm.hasSpecialDeath) {
			SetHPBarAlpha(0);
		}
	}

	private void LateUpdate() {
		position = EnemyHPBar.ActiveBosses.IndexOf(gameObject);
		MoveHPBar(new Vector2(objectPos.x, objectPos.y + (position * (health_bar.rectTransform.sizeDelta.y + (10f * Screen.height / 720f)))));
	}

#pragma warning restore IDE0051
}
