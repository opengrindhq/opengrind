class Solution {
    public int countAnagramPhrases(String[] words, String[][] phrases) {
        final long MOD = 1000000007L;
        Map<String, Integer> counts = new HashMap<>();
        for (String w : words) {
            counts.merge(sortedKey(w), 1, Integer::sum);
        }
        long total = 0;
        for (String[] phrase : phrases) {
            long ways = 1;
            for (String w : phrase) {
                ways = ways * counts.getOrDefault(sortedKey(w), 0) % MOD;
            }
            total = (total + ways) % MOD;
        }
        return (int) total;
    }

    private String sortedKey(String w) {
        char[] c = w.toCharArray();
        Arrays.sort(c);
        return new String(c);
    }
}
