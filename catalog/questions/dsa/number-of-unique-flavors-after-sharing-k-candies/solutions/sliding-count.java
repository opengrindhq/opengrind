class Solution {
    public int uniqueFlavorsAfterSharing(int[] candies, int k) {
        HashMap<Integer, Integer> kept = new HashMap<>();
        for (int c : candies) kept.merge(c, 1, Integer::sum);
        int distinct = kept.size();
        for (int i = 0; i < k; i++) {
            int c = candies[i];
            kept.merge(c, -1, Integer::sum);
            if (kept.get(c) == 0) distinct--;
        }
        int best = distinct;
        for (int start = 1; start <= candies.length - k; start++) {
            int back = candies[start - 1];
            if (kept.get(back) == 0) distinct++;
            kept.merge(back, 1, Integer::sum);
            int front = candies[start + k - 1];
            kept.merge(front, -1, Integer::sum);
            if (kept.get(front) == 0) distinct--;
            best = Math.max(best, distinct);
        }
        return best;
    }
}
