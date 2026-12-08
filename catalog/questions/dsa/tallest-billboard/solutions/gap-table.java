class Solution {
    public int tallestBillboard(int[] rods) {
        int total = 0;
        for (int rod : rods) total += rod;
        // best[g] = the tallest the shorter post can be when the posts differ by g (-1: not reachable)
        int[] best = new int[total + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int rod : rods) {
            int[] next = best.clone();  // leaving this rod out keeps every state
            for (int gap = 0; gap <= total; gap++) {
                if (best[gap] < 0) continue;
                int shorter = best[gap];
                next[gap + rod] = Math.max(next[gap + rod], shorter);  // the rod joins the taller post
                if (rod <= gap) {
                    next[gap - rod] = Math.max(next[gap - rod], shorter + rod);
                } else {
                    next[rod - gap] = Math.max(next[rod - gap], shorter + gap);
                }
            }
            best = next;
        }
        return best[0];
    }
}
