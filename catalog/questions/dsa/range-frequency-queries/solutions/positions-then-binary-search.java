class RangeFreqQuery {
    private final Map<Integer, List<Integer>> positions = new HashMap<>();

    public RangeFreqQuery(int[] arr) {
        for (int i = 0; i < arr.length; i++) {
            positions.computeIfAbsent(arr[i], key -> new ArrayList<>()).add(i);
        }
    }

    public int query(int left, int right, int value) {
        List<Integer> spots = positions.getOrDefault(value, Collections.emptyList());
        return firstAbove(spots, right) - firstAtLeast(spots, left);
    }

    // The number of entries in spots that are at most target.
    private int firstAbove(List<Integer> spots, int target) {
        int lo = 0, hi = spots.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (spots.get(mid) <= target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // The number of entries in spots that are below target.
    private int firstAtLeast(List<Integer> spots, int target) {
        int lo = 0, hi = spots.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (spots.get(mid) < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
