class Solution {
    public int minimumTime(String s) {
        int n = s.length();
        int[] fromLeft = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            int car = s.charAt(i - 1) == '1' ? 2 : 0;
            fromLeft[i] = Math.min(i, fromLeft[i - 1] + car);
        }
        int[] fromRight = new int[n + 1];
        for (int j = 1; j <= n; j++) {
            int car = s.charAt(n - j) == '1' ? 2 : 0;
            fromRight[j] = Math.min(j, fromRight[j - 1] + car);
        }
        int best = fromRight[n];
        for (int i = 0; i <= n; i++) {
            best = Math.min(best, fromLeft[i] + fromRight[n - i]);
        }
        return best;
    }
}
