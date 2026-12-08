class Solution {
    public int distributeCandies(int n, int limit) {
        int count = 0;
        for (int first = 0; first <= Math.min(n, limit); first++) {
            int rest = n - first;
            int low = Math.max(0, rest - limit);  // the second child needs at least this much so the third is within the limit
            int high = Math.min(rest, limit);
            if (high >= low) {
                count += high - low + 1;
            }
        }
        return count;
    }
}
