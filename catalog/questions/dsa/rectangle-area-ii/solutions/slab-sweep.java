class Solution {
    public int rectangleArea(int[][] rectangles) {
        final long MOD = 1000000007L;
        TreeSet<Integer> edges = new TreeSet<>();
        for (int[] r : rectangles) {
            edges.add(r[0]);
            edges.add(r[2]);
        }
        Integer[] xs = edges.toArray(new Integer[0]);
        long total = 0;
        for (int i = 0; i + 1 < xs.length; i++) {
            int left = xs[i], right = xs[i + 1];
            List<int[]> spans = new ArrayList<>();
            for (int[] r : rectangles) {
                if (r[0] <= left && right <= r[2]) {
                    spans.add(new int[] {r[1], r[3]});
                }
            }
            spans.sort((a, b) -> Integer.compare(a[0], b[0]));
            long covered = 0;
            boolean active = false;
            int low = 0, high = 0;
            for (int[] s : spans) {
                if (!active || s[0] > high) {
                    if (active) covered += high - low;
                    low = s[0];
                    high = s[1];
                    active = true;
                } else {
                    high = Math.max(high, s[1]);
                }
            }
            if (active) covered += high - low;
            total = (total + (long) (right - left) * covered) % MOD;
        }
        return (int) total;
    }
}
