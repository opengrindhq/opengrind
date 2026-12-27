class MajorityChecker {
    private final int[] arr;

    public MajorityChecker(int[] arr) {
        this.arr = arr;
    }

    public int query(int left, int right, int threshold) {
        // Count every value in the window, then return the one that reaches the threshold.
        Map<Integer, Integer> counts = new HashMap<>();
        for (int i = left; i <= right; i++) counts.merge(arr[i], 1, Integer::sum);
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey(), copies = entry.getValue();
            if (copies >= threshold) return value;
        }
        return -1;
    }
}
