class RangeModule {
    // Sorted {start, end} pairs, each one a stretch that is fully tracked.
    private List<int[]> pieces = new ArrayList<>();

    public RangeModule() {
    }

    public void addRange(int left, int right) {
        // Keep the stretches that are clearly apart; merge every stretch that overlaps or touches the new range.
        int low = left, high = right;  // the new range, which grows as stretches join it
        List<int[]> kept = new ArrayList<>();
        for (int[] piece : pieces) {
            int start = piece[0], end = piece[1];
            if (end < low || start > high) {
                kept.add(piece);
            } else {
                low = Math.min(low, start);
                high = Math.max(high, end);
            }
        }
        kept.add(new int[]{low, high});
        kept.sort((a, b) -> Integer.compare(a[0], b[0]));
        pieces = kept;
    }

    public boolean queryRange(int left, int right) {
        for (int[] piece : pieces) {
            if (piece[0] <= left && right <= piece[1]) {
                return true;
            }
        }
        return false;
    }

    public void removeRange(int left, int right) {
        List<int[]> kept = new ArrayList<>();
        for (int[] piece : pieces) {
            int start = piece[0], end = piece[1];
            if (end <= left || start >= right) {
                kept.add(piece);
                continue;
            }
            if (start < left) {
                kept.add(new int[]{start, left});
            }
            if (end > right) {
                kept.add(new int[]{right, end});
            }
        }
        pieces = kept;
    }
}
