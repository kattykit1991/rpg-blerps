public class QuestState
{
    // =========================
    // DER FROST IN ADER 4-B
    // =========================

    // Hat unser Abenteurer Hannos Auftrag angenommen?
    public bool QuestAccepted { get; set; } = false;

    // Wurde die Aetherheizung repariert?
    public bool HeatingRepaired { get; set; } = false;

    // Hat unser Abenteurer seine Belohnung erhalten?
    public bool RewardReceived { get; set; } = false;
}