class Solution {
    public int halveArray(int[] nums) {
        double[] values = new double[nums.length];
        double total = 0;
        for (int j = 0; j < nums.length; j++) {
            values[j] = nums[j];
            total += nums[j];
        }
        double goal = total / 2;
        double removed = 0;
        int ops = 0;
        while (removed < goal) {
            int i = 0;
            for (int j = 1; j < values.length; j++) {
                if (values[j] > values[i]) i = j;  // the biggest number now, the first one on a tie
            }
            double biggest = values[i];
            double half = biggest / 2;  // one half leaves the sum, the other stays
            values[i] = half;
            removed += half;
            ops++;
        }
        return ops;
    }
}
