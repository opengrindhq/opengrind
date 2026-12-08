import java.util.HashMap;
import java.util.Map;

/** Owns the slots and the campaigns by name, and checks every request before it changes anything. */
class Schedule {
    private final Map<String, Slot> slots = new HashMap<>();
    private final Map<String, Campaign> campaigns = new HashMap<>();

    boolean addSlot(String name, long start, long end) {
        if (name.isEmpty() || slots.containsKey(name) || start < 0 || end <= start) {
            return false;
        }
        slots.put(name, new Slot(name, new Window(start, end)));
        return true;
    }

    boolean addCampaign(String name, String slotName, int quota, int weight) {
        Slot slot = slots.get(slotName);
        if (name.isEmpty() || campaigns.containsKey(name) || slot == null || quota < 0 || weight < 1) {
            return false;
        }
        Campaign campaign = new Campaign(name, quota, weight);
        campaigns.put(name, campaign);
        slot.add(campaign);
        return true;
    }

    boolean alsoShow(String name, String slotName) {
        Campaign campaign = campaigns.get(name);
        Slot slot = slots.get(slotName);
        if (campaign == null || slot == null || slot.has(campaign)) {
            return false;
        }
        slot.add(campaign);
        return true;
    }

    boolean setWindow(String name, long start, long end) {
        Campaign campaign = campaigns.get(name);
        if (campaign == null || start < 0 || end <= start) {
            return false;
        }
        campaign.window = new Window(start, end);
        return true;
    }

    Campaign nextAd(String slotName, long now) {
        Slot slot = slots.get(slotName);
        return slot == null ? null : slot.serve(now);
    }

    int impressions(String name) {
        Campaign campaign = campaigns.get(name);
        return campaign == null ? 0 : campaign.shown;
    }
}
