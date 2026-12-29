class Solution {
    private static final long MOD = 1000000007L;

    public int possibleStringCount(String word, int k) {
        List<Integer> runs = new ArrayList<>();
        for (int i = 0; i < word.length();) {
            int j = i;
            while (j < word.length() && word.charAt(j) == word.charAt(i)) j++;
            runs.add(j - i);
            i = j;
        }
        long total = 1;
        for (int length : runs) total = total * length % MOD;
        int r = runs.size();
        // Every run keeps at least one letter, so with k or more runs no text is too short.
        if (r >= k) return (int) total;

        // The r first letters are always there. A text is short when it has fewer than `need` extra letters.
        int need = k - r;
        // ways[j] is how many texts of the runs so far have j extra letters.
        long[] empty = new long[need];
        empty[0] = 1;
        long[] ways = empty;
        for (int run = 0; run < r; run++) {
            int length = runs.get(run);
            long[] old = ways;
            // running[i] is the sum of the first i counts of the old row.
            long[] running = new long[need + 1];
            for (int i = 0; i < need; i++) running[i + 1] = running[i] + old[i];
            // This run adds 0 to `most` extra letters, so the text before it had from `low` to j.
            int most = length - 1;
            ways = new long[need];
            for (int j = 0; j < need; j++) {
                int low = Math.max(0, j - most);
                long whole = running[j + 1];
                long cut = running[low];
                ways[j] = (whole - cut) % MOD;
            }
        }
        long shortTexts = 0;
        for (long count : ways) shortTexts = (shortTexts + count) % MOD;
        return (int) ((total - shortTexts + MOD) % MOD);
    }
}
