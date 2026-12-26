class Solution {
    public int minCost(int[] arr, int k) {
        int n = arr.length;
        int[] dp = new int[n];
        for (int j = 1; j < n; j++) {
            int first = Math.max(0, j - k);
            int[] totals = new int[j - first];
            for (int i = first; i < j; i++) totals[i - first] = dp[i] + Math.abs(arr[j] - arr[i]);
            dp[j] = Arrays.stream(totals).min().getAsInt();
        }
        return dp[n - 1];
    }
}
