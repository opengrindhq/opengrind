class RangeFreqQuery {
    // value -> its positions, in increasing order
    private final Map<Integer, List<Integer>> positions = new HashMap<>();

    public RangeFreqQuery(int[] arr) {
        for (int i = 0; i < arr.length; i++) {
            positions.computeIfAbsent(arr[i], key -> new ArrayList<>()).add(i);
        }
    }

    public int query(int left, int right, int value) {
        List<Integer> spots = positions.getOrDefault(value, Collections.emptyList());
        int before = countBelow(spots, left);     // positions before the range
        int upTo = countBelow(spots, right + 1);  // positions at most right
        return upTo - before;
    }

    // How many positions in spots are below limit.
    private int countBelow(List<Integer> spots, int limit) {
        int lo = 0, hi = spots.size();
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            int spot = spots.get(mid);
            if (spot < limit) lo = mid + 1;  // spot and every position before it are below limit
            else hi = mid;                   // spot and every position after it are at least limit
        }
        return lo;
    }
}
