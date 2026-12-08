class Solution {
    public int numSquarefulPerms(int[] nums) {
        int n = nums.length;
        boolean[][] ok = new boolean[n][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                ok[i][j] = isSquare((long) nums[i] + nums[j]);
            }
        }
        long[][] ways = new long[1 << n][n];
        for (int i = 0; i < n; i++) {
            ways[1 << i][i] = 1;
        }
        for (int used = 1; used < (1 << n); used++) {
            for (int last = 0; last < n; last++) {
                long count = ways[used][last];
                if (count == 0) continue;
                for (int nxt = 0; nxt < n; nxt++) {
                    if (((used >> nxt) & 1) == 0 && ok[last][nxt]) {
                        ways[used | (1 << nxt)][nxt] += count;
                    }
                }
            }
        }
        long total = 0;
        for (int last = 0; last < n; last++) {
            total += ways[(1 << n) - 1][last];
        }
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        for (int c : counts.values()) {
            for (int f = 2; f <= c; f++) {
                total /= f;
            }
        }
        return (int) total;
    }

    private boolean isSquare(long s) {
        long r = (long) Math.sqrt((double) s);
        while (r * r > s) r--;
        while ((r + 1) * (r + 1) <= s) r++;
        return r * r == s;
    }
}
