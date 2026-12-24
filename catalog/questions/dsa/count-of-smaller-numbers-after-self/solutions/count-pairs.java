class Solution {
    public int[] countSmaller(int[] nums) {
        int n = nums.length;
        int[] counts = new int[n];
        for (int i = 0; i < n; i++) {
            int smaller = 0;
            for (int j = i + 1; j < n; j++) {
                int later = nums[j];
                if (later < nums[i]) {
                    smaller++;
                }
            }
            counts[i] = smaller;
        }
        return counts;
    }
}
