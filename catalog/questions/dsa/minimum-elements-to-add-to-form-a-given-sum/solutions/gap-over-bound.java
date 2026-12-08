class Solution {
    public int minElements(int[] nums, int limit, int goal) {
        long sum = 0;
        for (int x : nums) sum += x;
        long gap = Math.abs((long) goal - sum);
        // Each new value closes at most `limit` of the gap, so round the number of values up.
        return (int) ((gap + limit - 1) / limit);
    }
}
