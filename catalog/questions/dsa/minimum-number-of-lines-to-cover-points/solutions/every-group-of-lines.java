class Solution {
    private int full;
    // every different line through two or more points, as the points on it, one bit for each
    private final List<Integer> lines = new ArrayList<>();

    public int minLines(int[][] points) {
        int n = points.length;
        if (n == 1) return 1;
        full = (1 << n) - 1;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int x1 = points[i][0], y1 = points[i][1], x2 = points[j][0], y2 = points[j][1];
                int line = 0;
                for (int k = 0; k < n; k++) {
                    int x = points[k][0], y = points[k][1];
                    if ((x2 - x1) * (y - y1) == (y2 - y1) * (x - x1)) line |= 1 << k;
                }
                if (!lines.contains(line)) lines.add(line);
            }
        }
        int size = 1;
        while (!coversAll(0, size, new ArrayList<>())) size++;
        return size;
    }

    // Is there a group with `left` more lines, taken from start onward, that misses no point?
    private boolean coversAll(int start, int left, List<Integer> group) {
        if (left == 0) {
            int covered = 0;
            for (int g : group) covered |= lines.get(g);
            int missed = full & ~covered;
            return missed == 0;
        }
        for (int g = start; g < lines.size(); g++) {
            group.add(g);
            if (coversAll(g + 1, left - 1, group)) return true;
            group.remove(group.size() - 1);
        }
        return false;
    }
}
