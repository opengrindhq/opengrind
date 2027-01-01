class Solution {
    public long countEvenProductSubarrays(int[] nums) {
        long total = 0;
        long oddRun = 0;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] % 2 == 0) {
                oddRun = 0;
            } else {
                oddRun++;
            }
            int endsHere = i + 1;
            long evenHere = endsHere - oddRun;
            total += evenHere;
        }
        return total;
    }
}
