// 채널별 규칙을 한곳에 모은 표. 채널을 추가하면 Of에 한 줄만 더한다.
internal readonly struct SoundChannelSettings
{
    // 동시에 낼 수 있는 소리 수.
    public readonly int MaxVoices;
    public readonly string MixerGroupPath;
    // 사용자 볼륨 중 BGM 값을 쓴다. false면 효과음 값을 쓴다.
    public readonly bool UsesBgmVolume;
    // 메뉴 Pause에서 페이드 후 멈추고 복귀 시 이어서 재생한다.
    public readonly bool PausesWithGame;
    // 보이스가 모두 재생 중이면 새 요청을 버린다. false면 가장 오래된 소리를 교체한다.
    public readonly bool DropsNewWhenFull;
    // 같은 소리 ID의 최소 재생 간격을 매니저가 관리한다. 간격 값은 사운드 데이터 항목에 있다.
    public readonly bool LimitsRepeatInterval;

    private SoundChannelSettings(int maxVoices, string mixerGroupPath, bool usesBgmVolume = false,
        bool pausesWithGame = false, bool dropsNewWhenFull = false, bool limitsRepeatInterval = false)
    {
        MaxVoices = maxVoices;
        MixerGroupPath = mixerGroupPath;
        UsesBgmVolume = usesBgmVolume;
        PausesWithGame = pausesWithGame;
        DropsNewWhenFull = dropsNewWhenFull;
        LimitsRepeatInterval = limitsRepeatInterval;
    }

    // Bgm과 Sfx는 Master 바로 아래, 나머지 효과음 채널은 Sfx 아래에 있다.
    public static SoundChannelSettings Of(SoundChannel channel) => channel switch
    {
        SoundChannel.Bgm => new SoundChannelSettings(3, "Master/Bgm", usesBgmVolume: true),
        SoundChannel.Sfx => new SoundChannelSettings(16, "Master/Sfx"),
        SoundChannel.Ui => new SoundChannelSettings(4, "Master/Sfx/Ui"),
        SoundChannel.Player => new SoundChannelSettings(8, "Master/Sfx/Player", pausesWithGame: true),
        SoundChannel.Potion => new SoundChannelSettings(8, "Master/Sfx/Potion", pausesWithGame: true),
        // 사망음은 별도 보이스 풀을 쓰되 기존 Sfx 믹서와 볼륨을 공유한다.
        SoundChannel.EnemyDeath => new SoundChannelSettings(4, "Master/Sfx",
            dropsNewWhenFull: true, limitsRepeatInterval: true),
        _ => new SoundChannelSettings(16, $"Master/Sfx/{channel}")
    };
}
