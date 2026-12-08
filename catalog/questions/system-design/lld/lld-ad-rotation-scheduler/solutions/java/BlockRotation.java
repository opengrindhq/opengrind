import java.util.List;

/** Each campaign gets up to its weight in turns in a row, then the front moves on. */
class BlockRotation implements Rotation {
    private int cursor = 0;
    private int used = 0;

    @Override
    public Campaign pick(List<Campaign> entries, long now) {
        int n = entries.size();
        for (int step = 0; step < n; step++) {
            int i = (cursor + step) % n;
            Campaign campaign = entries.get(i);
            if (!campaign.canShow(now)) {
                continue;
            }
            if (step > 0) {
                used = 0;
            }
            used++;
            if (used >= campaign.weight) {
                cursor = (i + 1) % n;
                used = 0;
            } else {
                cursor = i;
            }
            return campaign;
        }
        return null;
    }
}
