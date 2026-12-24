class Solution {
    public int smallestDistancePair(int[] nums, int k) {
        int n = nums.length;
        int[] gaps = new int[n * (n - 1) / 2];
        int filled = 0;
        for (int i = 0; i < n; i++) {
            int first = nums[i];
            for (int j = i + 1; j < n; j++) gaps[filled++] = Math.abs(first - nums[j]);
        }
        int[] ordered = gaps.clone();
        Arrays.sort(ordered);
        int position = k - 1;  // places count from 1, positions from 0
        return ordered[position];
    }
}
