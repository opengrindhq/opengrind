class Solution {
    public int numberWays(int[][] hats) {
        final long MOD = 1_000_000_007L;
        int n = hats.length;
        List<List<Integer>> likes = new ArrayList<>();  // hat -> the people who like it
        for (int h = 0; h <= 40; h++) likes.add(new ArrayList<>());
        for (int p = 0; p < n; p++)
            for (int hat : hats[p]) likes.get(hat).add(p);

        int full = (1 << n) - 1;
        // ways[mask]: ways to hand the hats seen so far to exactly the people in mask
        long[] ways = new long[full + 1];
        ways[0] = 1;
        for (int hat = 1; hat <= 40; hat++)
            for (int mask = full; mask >= 0; mask--) {
                if (ways[mask] == 0) continue;
                for (int p : likes.get(hat))
                    if ((mask >> p & 1) == 0) {
                        int next = mask | (1 << p);
                        ways[next] = (ways[next] + ways[mask]) % MOD;
                    }
            }
        return (int) ways[full];
    }
}
