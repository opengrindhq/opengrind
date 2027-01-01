class Solution {
    public boolean hasTrailingZeros(int[] nums) {
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int first = nums[i];
                int second = nums[j];
                int both = first | second;
                if (both % 2 == 0) return true;
            }
        }
        return false;
    }
}
