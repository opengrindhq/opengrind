class Solution {
    public int[] applyOperations(int[] nums) {
        int[] values = nums.clone();
        int n = values.length;
        for (int i = 0; i < n - 1; i++) {
            int first = values[i], second = values[i + 1];
            if (first == second) {
                values[i] *= 2;
                values[i + 1] = 0;
            }
        }
        int[] kept = new int[n];  // starts as all zeros, so the end is already filled
        int k = 0;
        for (int v : values) {
            if (v != 0) kept[k++] = v;
        }
        return kept;
    }
}
