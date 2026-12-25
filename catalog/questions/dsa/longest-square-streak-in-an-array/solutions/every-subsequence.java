class Solution {
    public int longestSquareStreak(int[] nums) {
        int n = nums.length;
        int best = -1;
        // Each bit of picked says whether one value of the list is in the group.
        for (long picked = 1; picked < (1L << n); picked++) {
            List<Long> values = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((picked >> i & 1) == 1) values.add((long) nums[i]);
            }
            int size = values.size();
            if (size < 2) continue;
            Collections.sort(values);
            boolean works = true;
            for (int k = 0; k + 1 < size; k++) {
                long square = values.get(k) * values.get(k);
                if (values.get(k + 1) != square) works = false;
            }
            if (works) best = Math.max(best, size);
        }
        return best;
    }
}
