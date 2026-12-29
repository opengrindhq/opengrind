class Solution {
    public int countAnagramPhrases(String[] words, String[][] phrases) {
        final long MOD = 1000000007L;
        Map<String, Integer> counts = new HashMap<>();
        for (String word : words) {
            String key = sortedKey(word);
            counts.put(key, counts.getOrDefault(key, 0) + 1);
        }
        long total = 0;
        for (String[] phrase : phrases) {
            long ways = 1;
            for (String w : phrase) {
                String wanted = sortedKey(w);
                int choices = counts.getOrDefault(wanted, 0);
                ways = ways * choices % MOD;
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
