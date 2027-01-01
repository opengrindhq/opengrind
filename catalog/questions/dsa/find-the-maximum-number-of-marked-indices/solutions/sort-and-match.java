class Solution {
    public int maxNumOfMarkedIndices(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int half = values.length / 2;
        int small = 0;
        for (int big = half; big < values.length; big++) {
            int waiting = values[small];
            int partner = values[big];
            long need = 2L * waiting;
            if (small < half && need <= partner) {
                small++;
            }
        }
        return 2 * small;
    }
}
