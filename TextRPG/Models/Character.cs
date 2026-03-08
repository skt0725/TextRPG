using System;

namespace TextRPG.Models;

// 캐릭터 기본 추상 클래스
public abstract class Character
{
    #region 프로퍼티
    public string Name { get; protected set; }
    public int CurrentHp { get; protected  set; }
    public int MaxHp { get; protected set; }
    public int CurrentMp { get; protected set; }
    public int MaxMp { get; protected set; }
    public int AttackPower { get; protected set; }
    public int Defense { get; protected set; }
    public int Level { get; protected set; }
    // 생존 여부
    public bool IsAlive => CurrentHp > 0;

    #endregion

    #region 생성자

    protected Character(string name, int maxHp, int maxMp, int attackPower, int defense, int level)
    {
        Name = name;
        MaxHp = maxHp;
        CurrentHp = maxHp;
        MaxMp = maxMp;
        CurrentMp = maxMp;
        AttackPower = attackPower;
        Defense = defense;
        Level = level;
    }

    #endregion

    #region 메서드
    // 공통으로 사용할 메소드들
    // 추상 메서드(Abstract Method) : 자식 클래스에서 반드시 구현해야 하는 메서드
    public abstract int Attack(Character target);
    
    // 데미지 처리 메소드
    // 가상 메서드(Virtual Method) : 자식 클래스에서 필요에 따라 재정의할 수 있는 메서드
    public virtual int TakeDamage(int damage)
    {
        // 방어력 적용
        int actualDamage = Math.Max(1, damage - Defense);
        CurrentHp = Math.Max(0, CurrentHp - actualDamage);

        return actualDamage;
    }
    
    // 캐릭터 스탯 출력
    public virtual void DisplayInfo()
    {
        Console.Clear();
        Console.WriteLine($"==== {Name} 정보 ====");
        Console.WriteLine($"레벨: {Level}");
        Console.WriteLine($"체력: {CurrentHp}/{MaxHp}");
        Console.WriteLine($"마나: {CurrentMp}/{MaxMp}");
        Console.WriteLine($"공격력: {AttackPower}");
        Console.WriteLine($"방어력: {Defense}");
        Console.WriteLine($"====================");
        
    }
    
    // HP 회복 메서드
    public int HealHp(int amount)
    {
        int beforeHp = CurrentHp;
        // 회복 후 현재 HP가 최대 HP를 넘지 않도록
        CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
        return CurrentHp - beforeHp; // 실제로 회복된 HP 양 반환
    }
    
    // MP 회복 메서드
    public int HealMp(int amount)
    {
        int beforeMp = CurrentMp;
        // 회복 후 현재 MP가 최대 MP를 넘지 않도록
        CurrentMp = Math.Min(MaxMp, CurrentMp + amount);
        return CurrentMp - beforeMp; // 실제로 회복된 MP 양 반환
    }
    #endregion
}