class Solution {
    public int countAnagramPhrases(String[] words, String[][] phrases) {
        final long MOD = 1000000007L;
        long total = 0;
        for (String[] phrase : phrases) {
            long ways = 1;
            for (String w : phrase) {
                char[] target = sortedLetters(w);
                int choices = 0;
                for (String x : words) {
                    if (Arrays.equals(sortedLetters(x), target)) choices++;
                }
                ways = ways * choices % MOD;
            }
            total = (total + ways) % MOD;
        }
        return (int) total;
    }

    private char[] sortedLetters(String w) {
        char[] c = w.toCharArray();
        Arrays.sort(c);
        return c;
    }
}
