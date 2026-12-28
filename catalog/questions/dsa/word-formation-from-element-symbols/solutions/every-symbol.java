class Solution {
    private static final long MOD = 1000000007L;

    public int countFormations(String word, String[] symbols) {
        Set<String> allowed = new HashSet<>(Arrays.asList(symbols));
        int longest = 0;
        for (String s : symbols) longest = Math.max(longest, s.length());
        return (int) countFrom(0, word, allowed, longest);
    }

    private long countFrom(int start, String word, Set<String> allowed, int longest) {
        // In how many ways can the letters from start to the end be built?
        int n = word.length();
        if (start == n) return 1; // nothing is left: this way is finished
        long total = 0;
        for (int length = 1; length <= Math.min(longest, n - start); length++) {
            String piece = word.substring(start, start + length);
            if (allowed.contains(piece)) {
                long rest = countFrom(start + length, word, allowed, longest);
                total = (total + rest) % MOD;
            }
        }
        return total;
    }
}
