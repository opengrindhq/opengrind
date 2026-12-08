import java.util.ArrayList;
import java.util.List;

/** One banner slot: its window, its campaigns in the order added, and the rule that picks the next one. */
class Slot {
    final String name;
    final Window window;
    private final List<Campaign> entries = new ArrayList<>();
    private final Rotation rotation = new BlockRotation();

    Slot(String name, Window window) {
        this.name = name;
        this.window = window;
    }

    void add(Campaign campaign) {
        entries.add(campaign);
    }

    boolean has(Campaign campaign) {
        return entries.contains(campaign);
    }

    Campaign serve(long now) {
        if (!window.contains(now)) {
            return null;
        }
        Campaign campaign = rotation.pick(entries, now);
        if (campaign != null) {
            campaign.show();
        }
        return campaign;
    }
}
