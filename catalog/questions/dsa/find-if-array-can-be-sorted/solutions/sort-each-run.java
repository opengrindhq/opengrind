class Solution {
    public boolean canSortArray(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        int i = 0;
        while (i < n) {
            int bits = Integer.bitCount(nums[i]);
            int j = i;
            while (j < n && Integer.bitCount(nums[j]) == bits) j++;
            int[] run = Arrays.copyOfRange(nums, i, j);
            Arrays.sort(run);
            System.arraycopy(run, 0, result, i, run.length);
            i = j;
        }
        for (int k = 0; k + 1 < n; k++) {
            if (result[k] > result[k + 1]) return false;
        }
        return true;
    }
}
