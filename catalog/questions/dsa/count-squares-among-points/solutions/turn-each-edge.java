class Solution {
    public int countSquares(int[] xs, int[] ys) {
        Set<Long> pts = new HashSet<>();
        for (int i = 0; i < xs.length; i++) pts.add(key(xs[i], ys[i]));
        int count = 0;
        for (int i = 0; i < xs.length; i++) {
            for (int j = 0; j < xs.length; j++) {
                if (i == j) continue;
                int dx = xs[j] - xs[i], dy = ys[j] - ys[i];
                if (pts.contains(key(xs[i] - dy, ys[i] + dx)) && pts.contains(key(xs[j] - dy, ys[j] + dx))) count++;
            }
        }
        return count / 4;
    }

    private long key(int x, int y) {
        return (long) (x + 5000) * 10000 + (y + 5000);
    }
}
