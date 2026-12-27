class Solution {
    public int numSquarefulPerms(int[] nums) {
        int n = nums.length;
        long[][] sums = new long[n][n];
        List<List<Integer>> fits = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            fits.add(new ArrayList<>());
            for (int j = 0; j < n; j++) {
                sums[i][j] = (long) nums[i] + nums[j];
                if (isSquare(sums[i][j])) fits.get(i).add(j);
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
                for (int nxt : fits.get(last)) {
                    if (((used >> nxt) & 1) == 0) {
                        ways[used | (1 << nxt)][nxt] += count;
                    }
                }
            }
        }
        long total = 0;
        for (int last = 0; last < n; last++) {
            total += ways[(1 << n) - 1][last];
        }
        long answer = total;
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        for (int c : counts.values()) {
            for (int f = 2; f <= c; f++) {
                answer /= f;
            }
        }
        return (int) answer;
    }

    private boolean isSquare(long s) {
        long r = (long) Math.sqrt((double) s);
        while (r * r > s) r--;
        while ((r + 1) * (r + 1) <= s) r++;
        return r * r == s;
    }
}
