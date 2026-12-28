class Solution {
    public int countFormations(String word, String[] symbols) {
        final long MOD = 1000000007L;
        Set<String> allowed = new HashSet<>(Arrays.asList(symbols));
        int longest = 0;
        for (String s : symbols) longest = Math.max(longest, s.length());
        int n = word.length();
        // ways[k]: in how many ways the first k letters can be built
        long[] ways = new long[n + 1];
        ways[0] = 1; // one way to build nothing
        for (int end = 1; end <= n; end++) {
            for (int length = 1; length <= Math.min(longest, end); length++) {
                int start = end - length;
                String piece = word.substring(start, end);
                if (allowed.contains(piece)) {
                    ways[end] = (ways[end] + ways[start]) % MOD;
                }
            }
        }
        return (int) ways[n];
    }
}
