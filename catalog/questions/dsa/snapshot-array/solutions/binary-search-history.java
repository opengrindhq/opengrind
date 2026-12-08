class SnapshotArray {
    // sets are recorded under the snap that comes next
    private int snaps = 0;
    private final List<List<Integer>> ids = new ArrayList<>();
    private final List<List<Integer>> vals = new ArrayList<>();

    public SnapshotArray(int length) {
        for (int i = 0; i < length; i++) {
            List<Integer> first = new ArrayList<>();
            first.add(0);
            List<Integer> value = new ArrayList<>();
            value.add(0);
            ids.add(first);
            vals.add(value);
        }
    }

    public void set(int index, int val) {
        List<Integer> snapIds = ids.get(index);
        List<Integer> values = vals.get(index);
        int last = snapIds.size() - 1;
        if (snapIds.get(last) == snaps) {
            values.set(last, val);
        } else {
            snapIds.add(snaps);
            values.add(val);
        }
    }

    public int snap() {
        return snaps++;
    }

    public int get(int index, int snapId) {
        List<Integer> snapIds = ids.get(index);
        // the last position whose snap id is at or before snapId
        int lo = 0, hi = snapIds.size() - 1;
        while (lo < hi) {
            int mid = (lo + hi + 1) >>> 1;
            if (snapIds.get(mid) <= snapId) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return vals.get(index).get(lo);
    }
}
