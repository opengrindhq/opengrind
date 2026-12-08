class Solution {
    public int[] applyOperations(int[] nums) {
        int n = nums.length;
        int[] values = nums.clone();
        for (int i = 0; i + 1 < n; i++) {
            if (values[i] == values[i + 1]) {
                values[i] *= 2;
                values[i + 1] = 0;
            }
        }
        int[] result = new int[n];
        int k = 0;
        for (int v : values) {
            if (v != 0) result[k++] = v;
        }
        return result;
    }
}
