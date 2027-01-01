class Solution {
    public int maxNumOfMarkedIndices(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int half = values.length / 2;
        int small = 0;
        for (int big = half; big < values.length; big++) {
            long need = 2L * values[small];
            if (small < half && need <= values[big]) {
                small++;
            }
        }
        return 2 * small;
    }
}
