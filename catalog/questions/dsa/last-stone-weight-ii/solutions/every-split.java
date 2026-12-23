class Solution {
    public int lastStoneWeight(int[] stones) {
        int n = stones.length;
        int total = 0;
        for (int weight : stones) total += weight;
        int best = total;
        for (int mask = 0; mask < (1 << n); mask++) {
            // Bit i of the mask says whether stone i goes in this pile.
            int pile = 0;
            for (int i = 0; i < n; i++)
                if ((mask >> i & 1) == 1) pile += stones[i];
            int other = total - pile;
            int gap = Math.abs(other - pile);
            best = Math.min(best, gap);
        }
        return best;
    }
}
