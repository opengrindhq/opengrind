class Solution {
    public int countSubsets(int[] values, int low, int high) {
        int n = values.length;
        int count = 0;
        for (int mask = 0; mask < (1 << n); mask++) {
            long total = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) total += values[i];
            }
            if (low <= total && total <= high) count++;
        }
        return count;
    }
}
