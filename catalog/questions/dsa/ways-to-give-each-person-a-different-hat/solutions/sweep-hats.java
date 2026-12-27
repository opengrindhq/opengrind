class Solution {
    public int numberWays(int[][] hats) {
        final long MOD = 1_000_000_007L;
        int n = hats.length;
        List<List<Integer>> likes = new ArrayList<>();  // hat -> the people who like it
        for (int hat = 0; hat <= 40; hat++) likes.add(new ArrayList<>());
        for (int person = 0; person < n; person++)
            for (int hat : hats[person]) likes.get(hat).add(person);

        int full = (1 << n) - 1;
        // ways[mask]: ways to hand the hats seen so far to exactly the people in mask
        long[] ways = new long[full + 1];
        ways[0] = 1;
        for (int hat = 1; hat <= 40; hat++) {
            if (likes.get(hat).isEmpty()) continue;  // nobody can take it
            // largest first, so ways[mask] doesn't count this hat yet
            for (int mask = full; mask >= 0; mask--) {
                if (ways[mask] == 0) continue;
                for (int person : likes.get(hat)) {
                    if ((mask >> person & 1) == 0) {
                        int nxt = mask | (1 << person);
                        long before = ways[nxt];
                        long total = (before + ways[mask]) % MOD;
                        ways[nxt] = total;
                    }
                }
            }
        }
        return (int) ways[full];
    }
}
