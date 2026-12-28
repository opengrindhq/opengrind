class Solution {
    public long[] distance(int[] nums) {
        long[] arr = new long[nums.length];
        for (int i = 0; i < nums.length; i++) {
            long total = 0;
            for (int j = 0; j < nums.length; j++) {
                if (nums[j] == nums[i]) total += Math.abs(i - j);  // adds 0 when j is i itself
            }
            arr[i] = total;
        }
        return arr;
    }
}
