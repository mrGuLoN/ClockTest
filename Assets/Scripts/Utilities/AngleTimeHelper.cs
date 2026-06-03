using UnityEngine;


// Конвертация между углами стрелок и компонентами времени

public static class AngleTimeHelper
{
    private const float FullCircle = 360f;
    private const float HoursOnDial = 12f;         
    private const float MinutesOnDial = 60f;
    private const float SecondsOnDial = 60f;

    // Углы во время 
    public static int AngleToHour(float angleDeg)
    {
        angleDeg = NormalizeAngle(angleDeg);
        float hourFloat = (angleDeg / FullCircle) * HoursOnDial;
        return Mathf.FloorToInt(hourFloat) % 12;
    }

    public static int AngleToMinute(float angleDeg)
    {
        angleDeg = NormalizeAngle(angleDeg);
        float minuteFloat = (angleDeg / FullCircle) * MinutesOnDial;
        return Mathf.Clamp(Mathf.FloorToInt(minuteFloat), 0, 59);
    }

    public static int AngleToSecond(float angleDeg)
    {
        angleDeg = NormalizeAngle(angleDeg);
        float secondFloat = (angleDeg / FullCircle) * SecondsOnDial;
        return Mathf.Clamp(Mathf.FloorToInt(secondFloat), 0, 59);
    }

    // Время в углы
    
    public static float HourToAngle(int hour12, int minutes = 0)
    {
        hour12 %= 12;
        float angle = (hour12 * (FullCircle / HoursOnDial)) + (minutes * 0.5f);
        return angle % FullCircle;
    }
    public static float MinuteToAngle(int minutes, int seconds = 0)
    {
        float angle = (minutes * (FullCircle / MinutesOnDial)) + (seconds * 0.1f);
        return angle % FullCircle;
    }

    public static float SecondToAngle(int seconds)
    {
        float angle = seconds * (FullCircle / SecondsOnDial);
        return angle % FullCircle;
    }

    private static float NormalizeAngle(float angle)
    {
        angle %= FullCircle;
        if (angle < 0) angle += FullCircle;
        return angle;
    }
}