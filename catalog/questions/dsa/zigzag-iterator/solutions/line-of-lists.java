class ZigzagIterator {
    private final int[][] lists;
    private final Deque<int[]> line = new ArrayDeque<>();  // {which list, position of its next value}

    public ZigzagIterator(int[] v1, int[] v2) {
        lists = new int[][]{v1, v2};
        for (int which = 0; which < 2; which++) {
            if (lists[which].length > 0) line.add(new int[]{which, 0});
        }
    }

    public boolean hasNext() {
        return !line.isEmpty();
    }

    public int next() {
        int[] front = line.poll();
        int which = front[0], pos = front[1];
        int value = lists[which][pos];
        // Back in line only if the list still has a value to give.
        if (pos + 1 < lists[which].length) line.add(new int[]{which, pos + 1});
        return value;
    }
}
