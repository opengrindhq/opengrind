class ZigzagIterator {
    private final int[][] src;
    private final Deque<int[]> line = new ArrayDeque<>();

    public ZigzagIterator(int[] v1, int[] v2) {
        src = new int[][]{v1, v2};
        for (int w = 0; w < 2; w++) {
            if (src[w].length > 0) {
                line.add(new int[]{w, 0});
            }
        }
    }

    public boolean hasNext() {
        return !line.isEmpty();
    }

    public int next() {
        int[] cur = line.poll();
        int[] arr = src[cur[0]];
        if (cur[1] + 1 < arr.length) {
            line.add(new int[]{cur[0], cur[1] + 1});
        }
        return arr[cur[1]];
    }
}
