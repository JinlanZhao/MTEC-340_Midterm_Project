using UnityEngine;

public class SeasonSwitcher : MonoBehaviour
{
    public Sprite[] seasonSprites;

    public SpriteRenderer bg1;
    public SpriteRenderer bg2;

    public BGLooper loop1;
    public BGLooper loop2;

    private int currentSeasonIndex = -1;

    public void SetSeason(int index)
    {
        index = Mathf.Clamp(index, 0, seasonSprites.Length - 1);

        if (index == currentSeasonIndex)
            return;

        currentSeasonIndex = index;

        var s = seasonSprites[index];

        bg1.sprite = s;
        bg2.sprite = s;

        loop1.RecalculateWidth();
        loop2.RecalculateWidth();
    }
}