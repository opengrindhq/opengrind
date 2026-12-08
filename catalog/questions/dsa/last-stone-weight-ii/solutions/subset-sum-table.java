class Solution {
    public int lastStoneWeight(int[] stones) {
        int total = 0;
        for (int w : stones) total += w;
        boolean[] reachable = new boolean[total + 1];
        reachable[0] = true;
        for (int w : stones)
            for (int s = total; s >= w; s--)
                if (reachable[s - w]) reachable[s] = true;
        int best = 0;
        for (int s = 0; s <= total / 2; s++)
            if (reachable[s]) best = s;
        return total - 2 * best;
    }
}
