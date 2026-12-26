class Solution {
    public int minDistinguishingColumns(String[] strings) {
        int n = strings.length, k = strings[0].length();
        // One bit for each pair of strings. A position's mask holds the pairs it tells apart.
        long[] masks = new long[k];
        long everyone = 0L;
        int bit = 0;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++) {
                for (int c = 0; c < k; c++)
                    if (strings[i].charAt(c) != strings[j].charAt(c)) masks[c] |= 1L << bit;
                everyone |= 1L << bit;
                bit++;
            }
        Set<Long> columnSet = new HashSet<>();
        for (long m : masks) if (m != 0L) columnSet.add(m);
        List<Long> columns = new ArrayList<>(columnSet);
        Set<Long> seen = new HashSet<>();
        seen.add(everyone);
        List<Long> level = new ArrayList<>();
        level.add(everyone);
        int steps = 0;
        while (true) {
            steps++;
            List<Long> nxt = new ArrayList<>();
            for (long s : level)
                for (long m : columns) {
                    // s: the pairs still tied. t: the ones left after checking this position too.
                    long t = s & ~m;
                    if (t == 0L) return steps;
                    if (t != s && seen.add(t)) nxt.add(t);
                }
            level = nxt;
        }
    }
}
