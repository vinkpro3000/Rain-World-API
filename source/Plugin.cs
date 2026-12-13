using BepInEx;
namespace RainWorldApi;
[BepInPlugin("vink_rw_API","RW_API","0.1.0")]
public class RW_API: BaseUnityPlugin
{
    private bool isinit;
    private void Awake()
    {
        Logger.LogInfo("RW_API started!");
    }
        public void OnEnable()
        {
            if (isinit) return;
            isinit = true;
            On.Player.checkInput += player_input_override;

        }
        public void OnDisable()
    {
        if (!isinit) return;
        isinit = false;
        On.Player.checkInput -= player_input_override;
    }

    private void player_input_override(On.Player.orig_checkInput orig, Player self)
    {
        orig(self);
        self.input[0].x = 1;
    }
    
    
}
