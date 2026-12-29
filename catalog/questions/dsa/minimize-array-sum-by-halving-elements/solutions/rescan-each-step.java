class Solution {
    public long minSumAfterHalving(int[] nums, int k) {
        int[] values = nums.clone();
        for (int op = 0; op < k; op++) {
            int i = 0; // the largest element now, the first one on a tie
            for (int j = 1; j < values.length; j++) {
                if (values[j] > values[i]) i = j;
            }
            int largest = values[i];
            int half = largest / 2;
            int saved = largest - half; // what this halving takes off the sum
            if (saved == 0) break;      // every element is 0
            values[i] = half;
        }
        long total = 0;
        for (int x : values) total += x;
        return total;
    }
}
