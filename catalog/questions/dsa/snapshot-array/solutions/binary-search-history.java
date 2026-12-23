class SnapshotArray {
    private int snapCount = 0;  // sets are recorded under the snap that comes next
    private final List<List<Integer>> snapIds = new ArrayList<>();
    private final List<List<Integer>> values = new ArrayList<>();

    public SnapshotArray(int length) {
        for (int i = 0; i < length; i++) {
            snapIds.add(new ArrayList<>(List.of(0)));
            values.add(new ArrayList<>(List.of(0)));
        }
    }

    public void set(int index, int val) {
        List<Integer> ids = snapIds.get(index);
        int last = ids.size() - 1;
        if (ids.get(last) == snapCount) {
            values.get(index).set(last, val);
        } else {
            ids.add(snapCount);
            values.get(index).add(val);
        }
    }

    public int snap() {
        snapCount++;
        return snapCount - 1;
    }

    public int get(int index, int snapId) {
        List<Integer> ids = snapIds.get(index);
        // the last position whose snap id is at or before snapId
        int lo = 0, hi = ids.size() - 1;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (ids.get(mid) <= snapId) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return values.get(index).get(lo);
    }
}
