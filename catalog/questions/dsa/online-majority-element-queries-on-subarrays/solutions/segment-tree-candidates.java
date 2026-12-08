class MajorityChecker {
    private final int size;
    // Each node holds a candidate value and a count from pairing off different values inside its range.
    private final int[] value;
    private final int[] count;
    private final Map<Integer, List<Integer>> positions = new HashMap<>();

    public MajorityChecker(int[] arr) {
        int s = 1;
        while (s < arr.length) s *= 2;
        size = s;
        value = new int[2 * s];
        count = new int[2 * s];
        for (int i = 0; i < arr.length; i++) {
            value[s + i] = arr[i];
            count[s + i] = 1;
            positions.computeIfAbsent(arr[i], key -> new ArrayList<>()).add(i);
        }
        for (int node = s - 1; node >= 1; node--) pull(node);
    }

    public int query(int left, int right, int threshold) {
        int[] acc = {0, 0};
        int lo = left + size, hi = right + size + 1;
        while (lo < hi) {
            if ((lo & 1) == 1) {
                absorb(acc, value[lo], count[lo]);
                lo++;
            }
            if ((hi & 1) == 1) {
                hi--;
                absorb(acc, value[hi], count[hi]);
            }
            lo >>= 1;
            hi >>= 1;
        }
        List<Integer> pos = positions.get(acc[0]);
        if (pos == null) return -1;
        int occurrences = lowerBound(pos, right + 1) - lowerBound(pos, left);
        return occurrences >= threshold ? acc[0] : -1;
    }

    private void pull(int node) {
        int[] acc = {value[2 * node], count[2 * node]};
        absorb(acc, value[2 * node + 1], count[2 * node + 1]);
        value[node] = acc[0];
        count[node] = acc[1];
    }

    // Pairs the candidate in acc with (v, c): equal values add up, and different values cancel one each.
    private static void absorb(int[] acc, int v, int c) {
        if (c == 0) return;
        if (acc[1] == 0) {
            acc[0] = v;
            acc[1] = c;
        } else if (acc[0] == v) {
            acc[1] += c;
        } else if (acc[1] >= c) {
            acc[1] -= c;
        } else {
            acc[0] = v;
            acc[1] = c - acc[1];
        }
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
