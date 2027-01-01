class Solution {
    public long countPairs(int[] nums) {
        long total = 0;
        int n = nums.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long x = nums[i], y = nums[j];
                long near = Math.min(Math.abs(x - y), Math.abs(x + y));
                long far = Math.max(Math.abs(x - y), Math.abs(x + y));
                long smaller = Math.min(Math.abs(x), Math.abs(y));
                long larger = Math.max(Math.abs(x), Math.abs(y));
                if (near <= smaller && far >= larger) total++;
            }
        }
        return total;
    }
}
