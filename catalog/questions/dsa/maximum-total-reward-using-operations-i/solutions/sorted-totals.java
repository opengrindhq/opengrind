class Solution {
    public int maxTotalReward(int[] rewardValues) {
        int[] values = rewardValues.clone();
        Arrays.sort(values);
        int top = 2 * values[values.length - 1];
        boolean[] reachable = new boolean[top + 1];
        reachable[0] = true;
        for (int value : values) {
            // A total can take this value only when it is below the value.
            for (int total = value - 1; total >= 0; total--) {
                if (reachable[total]) {
                    reachable[total + value] = true;
                }
            }
        }
        for (int total = top; total > 0; total--) {
            if (reachable[total]) {
                return total;
            }
        }
        return 0;
    }
}
