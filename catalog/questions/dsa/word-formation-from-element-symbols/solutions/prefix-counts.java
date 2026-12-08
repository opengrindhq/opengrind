class Solution {
    public int countFormations(String word, String[] symbols) {
        final long MOD = 1000000007L;
        Set<String> allowed = new HashSet<>(Arrays.asList(symbols));
        int longest = 0;
        for (String s : symbols) longest = Math.max(longest, s.length());
        int n = word.length();
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int end = 1; end <= n; end++) {
            for (int len = 1; len <= Math.min(longest, end); len++) {
                if (allowed.contains(word.substring(end - len, end))) {
                    ways[end] = (ways[end] + ways[end - len]) % MOD;
                }
            }
        }
        return (int) ways[n];
    }
}
