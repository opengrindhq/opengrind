class Solution {
    public int numWays(String[] words, String target) {
        final long MOD = 1_000_000_007L;
        int width = words[0].length();
        int m = target.length();
        // ways[i]: how many ways there are to spell target[:i] using the columns seen so far.
        long[] ways = new long[m + 1];
        ways[0] = 1;
        for (int k = 0; k < width; k++) {
            // How many words hold each letter in this column.
            long[] letterCount = new long[26];
            for (String word : words) letterCount[word.charAt(k) - 'a']++;
            for (int i = m; i >= 1; i--) {
                ways[i] = (ways[i] + ways[i - 1] * letterCount[target.charAt(i - 1) - 'a']) % MOD;
            }
        }
        return (int) ways[m];
    }
}
