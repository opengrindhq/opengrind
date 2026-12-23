class SnapshotArray {
    private int snapCount = 0;  // sets are recorded under the snap that comes next
    private final List<List<int[]>> history = new ArrayList<>();

    public SnapshotArray(int length) {
        for (int i = 0; i < length; i++) {
            List<int[]> past = new ArrayList<>();
            past.add(new int[] {0, 0});
            history.add(past);
        }
    }

    public void set(int index, int val) {
        List<int[]> past = history.get(index);
        int[] last = past.get(past.size() - 1);
        if (last[0] == snapCount) {
            last[1] = val;
        } else {
            past.add(new int[] {snapCount, val});
        }
    }

    public int snap() {
        snapCount++;
        return snapCount - 1;
    }

    public int get(int index, int snapId) {
        List<int[]> past = history.get(index);
        for (int pos = past.size() - 1; pos >= 0; pos--) {
            int takenAt = past.get(pos)[0], val = past.get(pos)[1];
            if (takenAt <= snapId) return val;
        }
        return 0;
    }
}
