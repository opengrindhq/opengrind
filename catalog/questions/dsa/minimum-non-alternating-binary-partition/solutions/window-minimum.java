class Solution {
    public int minPieces(String s, int frame) {
        int n = s.length();
        final int INF = 1000000000;
        int[] dp = new int[n + 1];
        Arrays.fill(dp, INF);
        dp[0] = 0;
        ArrayDeque<Integer> window = new ArrayDeque<>();
        int pushed = -1, lastPair = -1;
        for (int i = 1; i <= n; i++) {
            if (i >= 2 && s.charAt(i - 2) == s.charAt(i - 1)) lastPair = i - 2;
            while (pushed < lastPair) {
                pushed++;
                while (!window.isEmpty() && dp[window.peekLast()] >= dp[pushed]) window.pollLast();
                window.addLast(pushed);
            }
            int low = Math.max(0, i - frame);
            while (!window.isEmpty() && window.peekFirst() < low) window.pollFirst();
            if (!window.isEmpty()) dp[i] = dp[window.peekFirst()] + 1;
        }
        return dp[n] >= INF ? -1 : dp[n];
    }
}
