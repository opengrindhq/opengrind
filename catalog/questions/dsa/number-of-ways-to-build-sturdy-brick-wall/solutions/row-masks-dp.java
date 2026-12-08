class Solution {
    public int countSturdyWalls(int height, int width, int[] bricks) {
        long mod = 1000000007L;
        List<Integer> rows = new ArrayList<>();
        buildRows(0, width, bricks, 0, rows);
        int n = rows.size();
        long[] ways = new long[n];
        Arrays.fill(ways, 1);
        for (int step = 1; step < height; step++) {
            long[] next = new long[n];
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    if ((rows.get(i) & rows.get(j)) == 0) {
                        next[i] = (next[i] + ways[j]) % mod;
                    }
                }
            }
            ways = next;
        }
        long total = 0;
        for (long w : ways) {
            total = (total + w) % mod;
        }
        return (int) total;
    }

    private static void buildRows(int pos, int width, int[] bricks, int gaps, List<Integer> rows) {
        if (pos == width) {
            rows.add(gaps);
            return;
        }
        for (int brick : bricks) {
            int nxt = pos + brick;
            if (nxt > width) continue;
            int gapBit = nxt < width ? (1 << nxt) : 0;
            buildRows(nxt, width, bricks, gaps | gapBit, rows);
        }
    }
}
