class Solution {
    public int maxDistinctElements(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        long last = Long.MIN_VALUE / 4;
        int count = 0;
        for (int x : values) {
            long spot = Math.max((long) x - k, last + 1);
            if (spot <= (long) x + k) {
                count++;
                last = spot;
            }
        }
        return count;
    }
}
