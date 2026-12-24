class Solution {
    public int tallestBillboard(int[] rods) {
        int total = 0;
        for (int rod : rods) total += rod;
        // best[gap] = the tallest the shorter post can be when the posts differ by gap (-1: not reached)
        int[] best = new int[total + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int rod : rods) {
            int[] nxt = best.clone();  // leaving this rod out keeps every entry
            for (int gap = 0; gap <= total; gap++) {
                int shorter = best[gap];
                if (shorter < 0) continue;
                // the rod joins the taller post: the gap grows, the shorter post stays
                int wider = gap + rod;
                nxt[wider] = Math.max(nxt[wider], shorter);
                // the rod joins the shorter post; if that passes the taller one, the posts swap roles
                int newGap, newShorter;
                if (rod <= gap) {
                    newGap = gap - rod;
                    newShorter = shorter + rod;
                } else {
                    newGap = rod - gap;
                    newShorter = shorter + gap;
                }
                nxt[newGap] = Math.max(nxt[newGap], newShorter);
            }
            best = nxt;
        }
        return best[0];
    }
}
