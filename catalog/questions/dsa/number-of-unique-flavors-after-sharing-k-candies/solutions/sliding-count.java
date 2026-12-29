class Solution {
    public int uniqueFlavorsAfterSharing(int[] candies, int k) {
        HashMap<Integer, Integer> kept = new HashMap<>();
        for (int c : candies) kept.merge(c, 1, Integer::sum);
        int distinct = kept.size();
        // Give away the first block, candies 0 to k - 1.
        for (int i = 0; i < k; i++) {
            int c = candies[i];
            kept.merge(c, -1, Integer::sum);
            if (kept.get(c) == 0) distinct--;
        }
        int best = distinct;
        for (int start = 1; start <= candies.length - k; start++) {
            // The candy just behind the block comes back.
            int back = candies[start - 1];
            if (kept.get(back) == 0) distinct++;
            kept.merge(back, 1, Integer::sum);
            // The candy at the front of the block is given away.
            int front = candies[start + k - 1];
            kept.merge(front, -1, Integer::sum);
            int remaining = kept.get(front);
            if (remaining == 0) distinct--;
            best = Math.max(best, distinct);
        }
        return best;
    }
}
