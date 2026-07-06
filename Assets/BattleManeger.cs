using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    public Character hero;
    public Character enemy;

    public TMP_Text heroHPText;
    public TMP_Text enemyHPText;
    public TMP_Text messageText;
    public Slider heroHPBar;
    public Slider enemyHPBar;
    public GameObject topMenu;
    public GameObject attackMenu;

    enum BattleState { PlayerTurn, BattleOver }
    BattleState state;

    int enemyCount = 0;
    string battleLog = "";
    int specialGauge = 0;              // 今たまっているゲージ
    int specialGaugeMax = 3;           // 発動に必要なターン数

    // 敵マーモットの形容詞（前から順に、だんだん強そうな並び）
    string[] enemyAdjectives = {
        "ねぼけた", "ちびっこい", "おっとりした",
        "ムキムキな", "すばしっこい", "インテリな", "おしゃべりな",
        "ベテランの", "どっしりした", "でんせつの"
    };

    void Start()
    {
        SetupNextEnemy();
    }

    void Update()
    {
        UpdateUI();

        if (state == BattleState.PlayerTurn)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) { AttackBite(); }
            if (Input.GetKeyDown(KeyCode.Alpha2)) { AttackTackle(); }
            if (Input.GetKeyDown(KeyCode.Alpha3)) { UseItem(); }
            if (Input.GetKeyDown(KeyCode.Alpha4)) { Surrender(); }
        }
    }

    void AddMessage(string msg)
    {
        Debug.Log(msg);
        battleLog += msg + "\n";
        messageText.text = battleLog;
    }

    void ClearMessages()
    {
        battleLog = "";
        messageText.text = "";
    }

    void SetupNextEnemy()
    {
        enemyCount++;

        int index = enemyCount - 1;
        if (index >= enemyAdjectives.Length)
        {
            index = enemyAdjectives.Length - 1;   // 用意した形容詞を超えたら最後ので固定
        }
        enemy.characterName = enemyAdjectives[index] + "マーモット";

        enemy.maxHP = 40 + enemyCount * 20;
        enemy.currentHP = enemy.maxHP;
        enemy.attackPower = 6 + enemyCount * 4;

        AddMessage(enemy.characterName + " とけんか開始！");

        state = BattleState.PlayerTurn;
        ShowCommands();
    }

    void ShowCommands()
    {
        AddMessage(hero.characterName + " はどうする？");
    }

    // 「かみつく」ボタンから呼ばれる
    public void AttackBite()
    {
        DoAttack("かみついた", hero.attackPower);
    }

    // 「タックル」ボタンから呼ばれる
    public void AttackTackle()
    {
        DoAttack("タックルした", hero.attackPower + 8);
    }

    // 「押し合い」ボタンから呼ばれる必殺技
    public void SpecialAttack()
    {
        if (state != BattleState.PlayerTurn) return;

        // ゲージがたまっていなければ発動できない
        if (specialGauge < specialGaugeMax)
        {
            ClearMessages();
            AddMessage("まだ押し合いの力がたまっていない！（あと " + (specialGaugeMax - specialGauge) + " ターン）");
            return;
        }

        ClearMessages();
        CloseAttackMenu();

        int damage = hero.attackPower * 3;   // 通常のかみつくの3倍の威力
        enemy.TakeDamage(damage);
        AddMessage(hero.characterName + " のひっさつ・おしくらまんじゅう！ " + enemy.characterName + " をぐいぐい押した！（" + damage + " ダメージ！）");

        specialGauge = 0;   // 使ったらゲージを空に戻す

        if (enemy.currentHP <= 0)
        {
            AddMessage(hero.characterName + " はけんかに勝った！");
            hero.GainExp(50);
            AddMessage(hero.characterName + " は次のけんか相手をみつけた！");
            SetupNextEnemy();
            return;
        }

        EnemyAttack();
    }

    // 実際の攻撃処理（技名とダメージを受け取って共通で処理する）
    void DoAttack(string actionName, int damage)
    {
        if (state != BattleState.PlayerTurn) return;
        ClearMessages();
        CloseAttackMenu();

        enemy.TakeDamage(damage);
        AddMessage(hero.characterName + " は" + actionName + "！ " + enemy.characterName + " に " + damage + " ダメージ！");

        if (enemy.currentHP <= 0)
        {
            AddMessage(hero.characterName + " はけんかに勝った！");
            hero.GainExp(50);
            AddMessage(hero.characterName + " は次のけんか相手をみつけた！");
            SetupNextEnemy();
            return;
        }

        EnemyAttack();
    }

    void EnemyAttack()
    {
        if (specialGauge < specialGaugeMax) { specialGauge++; }

        hero.TakeDamage(enemy.attackPower);
        AddMessage(enemy.characterName + " はかみついた！ " + hero.characterName + " に " + enemy.attackPower + " ダメージ！");

        if (hero.currentHP <= 0)
        {
            AddMessage(hero.characterName + " は負けてしまった...");
            AddMessage("これまでに " + (enemyCount - 1) + " ひきに勝った！");
            state = BattleState.BattleOver;
            return;
        }

        ShowCommands();
    }

    public void UseItem()
    {
        if (state != BattleState.PlayerTurn) return;
        ClearMessages();

        if (hero.grassCount <= 0)
        {
            AddMessage("おいしい牧草を持っていない！");
            ShowCommands();
            return;
        }

        hero.grassCount--;
        hero.Heal(30);
        AddMessage(hero.characterName + " はおいしい牧草をほおばった！ げんきが回復した！（残り " + hero.grassCount + " 個）");

        EnemyAttack();
    }

    public void Surrender()
    {
        if (state != BattleState.PlayerTurn) return;
        ClearMessages();
        AddMessage(hero.characterName + " はけんか相手を忘れた。だれだっけこの子...？");
        AddMessage("これまでに " + (enemyCount - 1) + " ひきに勝った！");
        state = BattleState.BattleOver;
    }

    // 「こうげき」ボタン → 技メニューを開く
    public void OpenAttackMenu()
    {
        if (state != BattleState.PlayerTurn) return;
        topMenu.SetActive(false);
        attackMenu.SetActive(true);
    }

    // 「もどる」ボタン → トップメニューに戻る
    public void CloseAttackMenu()
    {
        topMenu.SetActive(true);
        attackMenu.SetActive(false);
    }

    void UpdateUI()
    {
        heroHPText.text = hero.characterName + "  げんき " + hero.currentHP + " / " + hero.maxHP + "  Lv." + hero.level;
        heroHPText.text = hero.characterName + "  げんき " + hero.currentHP + " / " + hero.maxHP + "  Lv." + hero.level + "  押し合い:" + specialGauge + "/" + specialGaugeMax;
        enemyHPText.text = enemy.characterName + "  げんき " + enemy.currentHP + " / " + enemy.maxHP;

        heroHPBar.maxValue = hero.maxHP;      // バーの最大値＝最大げんき
        heroHPBar.value = hero.currentHP;     // バーの今の値＝現在のげんき

        enemyHPBar.maxValue = enemy.maxHP;
        enemyHPBar.value = enemy.currentHP;
    }
}