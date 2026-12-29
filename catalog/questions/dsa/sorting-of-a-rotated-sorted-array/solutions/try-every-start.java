class Solution {
    public int[] sortRotated(int[] nums) {
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            int[] out = new int[n];
            System.arraycopy(nums, start, out, 0, n - start);
            System.arraycopy(nums, 0, out, n - start, start);
            int drop = 0;
            for (int i = 1; i < n; i++) {
                int before = out[i - 1];
                int value = out[i];
                if (value < before) {
                    drop = i;
                    break;
                }
            }
            if (drop == 0) {
                return out;
            }
        }
        return nums.clone();
    }
}
