import java.util.Arrays;

class Solution {
    public int rangeSum(int[] nums, int n, int left, int right) {
        final long MOD = 1_000_000_007L;
        int[] sums = new int[n * (n + 1) / 2];
        int size = 0;
        for (int i = 0; i < n; i++) {
            int total = 0;
            for (int j = i; j < n; j++) {
                total += nums[j];
                sums[size++] = total;
            }
        }
        Arrays.sort(sums);
        long answer = 0;
        for (int p = left - 1; p < right; p++) answer += sums[p];
        return (int) (answer % MOD);
    }
}
