/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class AdScheduler {
    private final Schedule schedule = new Schedule();

    public AdScheduler() {
    }

    public boolean addSlot(String slot, long start, long end) {
        return schedule.addSlot(slot, start, end);
    }

    public boolean addCampaign(String campaign, String slot, int quota) {
        return schedule.addCampaign(campaign, slot, quota, 1);
    }

    public boolean addWeightedCampaign(String campaign, String slot, int quota, int weight) {
        return schedule.addCampaign(campaign, slot, quota, weight);
    }

    public String nextAd(String slot, long now) {
        Campaign picked = schedule.nextAd(slot, now);
        return picked == null ? "" : picked.name;
    }

    public int impressions(String campaign) {
        return schedule.impressions(campaign);
    }

    public boolean alsoShow(String campaign, String slot) {
        return schedule.alsoShow(campaign, slot);
    }

    public boolean setWindow(String campaign, long start, long end) {
        return schedule.setWindow(campaign, start, end);
    }
}
