class RangeModule {
    // Maps the start of each tracked piece to its end. Pieces are sorted and never overlap or touch.
    private final TreeMap<Integer, Integer> pieces = new TreeMap<>();

    public RangeModule() {
    }

    public void addRange(int left, int right) {
        int start = left, end = right;
        // A piece that starts at or before left may already reach it, so it joins the new range.
        Map.Entry<Integer, Integer> before = pieces.floorEntry(left);
        if (before != null && before.getValue() >= left) {
            start = before.getKey();
            end = Math.max(end, before.getValue());
            pieces.remove(before.getKey());
        }
        // Every piece that starts at or before right touches or overlaps the new range.
        Map.Entry<Integer, Integer> next = pieces.ceilingEntry(left);
        while (next != null && next.getKey() <= right) {
            end = Math.max(end, next.getValue());
            pieces.remove(next.getKey());
            next = pieces.ceilingEntry(left);
        }
        pieces.put(start, end);
    }

    public boolean queryRange(int left, int right) {
        Map.Entry<Integer, Integer> before = pieces.floorEntry(left);
        return before != null && before.getValue() >= right;
    }

    public void removeRange(int left, int right) {
        // Start at the piece that may cover left, then visit every piece that begins before right.
        Integer key = pieces.floorKey(left);
        if (key == null || pieces.get(key) <= left) {
            key = pieces.ceilingKey(left);
        }
        while (key != null && key < right) {
            int start = key;
            int end = pieces.remove(key);
            if (start < left) {
                pieces.put(start, left);
            }
            if (end > right) {
                pieces.put(right, end);
            }
            key = pieces.ceilingKey(start + 1);
        }
    }
}
