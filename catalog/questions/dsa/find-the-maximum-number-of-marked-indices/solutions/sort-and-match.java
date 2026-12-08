class Solution {
    public int maxNumOfMarkedIndices(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int half = values.length / 2;
        int small = 0;
        for (int big = half; big < values.length; big++) {
            if (small < half && 2L * values[small] <= values[big]) {
                small++;
            }
        }
        return 2 * small;
    }
}
