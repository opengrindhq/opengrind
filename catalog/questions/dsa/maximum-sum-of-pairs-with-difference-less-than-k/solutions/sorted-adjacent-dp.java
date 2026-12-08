class Solution {
    public int maxClosePairSum(int[] arr, int k) {
        int[] s = arr.clone();
        Arrays.sort(s);
        int n = s.length;
        int[] best = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            best[i] = best[i - 1];
            if (i >= 2 && s[i - 1] - s[i - 2] < k) {
                best[i] = Math.max(best[i], best[i - 2] + s[i - 1] + s[i - 2]);
            }
        }
        return best[n];
    }
}
