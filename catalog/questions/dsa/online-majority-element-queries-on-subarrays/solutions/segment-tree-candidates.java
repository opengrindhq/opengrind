class MajorityChecker {
    private final int size;
    // Each node keeps what is left of its stretch after pairing off different values:
    // one value, and how many extra copies of it. The children of a node are 2 * node and 2 * node + 1.
    private final int[] value;
    private final int[] extra;
    // Where each value appears, in increasing order.
    private final Map<Integer, List<Integer>> positions = new HashMap<>();

    public MajorityChecker(int[] arr) {
        int leaves = 1;
        while (leaves < arr.length) leaves *= 2;
        size = leaves;
        value = new int[2 * size];
        extra = new int[2 * size];
        for (int i = 0; i < arr.length; i++) {
            value[size + i] = arr[i];
            extra[size + i] = 1;
            positions.computeIfAbsent(arr[i], key -> new ArrayList<>()).add(i);
        }
        for (int node = size - 1; node >= 1; node--) pull(node);
    }

    // Fills a node from its two children.
    private void pull(int node) {
        int a = 2 * node, b = 2 * node + 1;
        int[] joined = merge(value[a], extra[a], value[b], extra[b]);
        value[node] = joined[0];
        extra[node] = joined[1];
    }

    // Equal values add up. Different values cancel one for one, and the larger side keeps the rest.
    private static int[] merge(int v1, int e1, int v2, int e2) {
        if (e1 == 0) return new int[] {v2, e2};
        if (e2 == 0) return new int[] {v1, e1};
        if (v1 == v2) return new int[] {v1, e1 + e2};
        if (e1 >= e2) return new int[] {v1, e1 - e2};
        return new int[] {v2, e2 - e1};
    }

    public int query(int left, int right, int threshold) {
        int candidate = 0, candidateExtra = 0;
        int lo = left + size, hi = right + size + 1;
        // Climb from the leaves. Take a node whole when its parent would reach outside the window.
        while (lo < hi) {
            if (lo % 2 == 1) {
                int taken = lo;
                int[] merged = merge(candidate, candidateExtra, value[taken], extra[taken]);
                candidate = merged[0];
                candidateExtra = merged[1];
                lo++;
            }
            if (hi % 2 == 1) {
                hi--;
                int taken = hi;
                int[] merged = merge(candidate, candidateExtra, value[taken], extra[taken]);
                candidate = merged[0];
                candidateExtra = merged[1];
            }
            lo /= 2;
            hi /= 2;
        }
        // No other value can reach the threshold, so counting this one settles it.
        List<Integer> pos = positions.getOrDefault(candidate, List.of());
        int first = lowerBound(pos, left);
        int past = lowerBound(pos, right + 1);
        int occurrences = past - first;
        return occurrences >= threshold ? candidate : -1;
    }

    // The first index whose value is at least target.
    private static int lowerBound(List<Integer> xs, int target) {
        int lo = 0, hi = xs.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (xs.get(mid) < target) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
