class Solution {
    public int minimumDifference(int[] nums) {
        long total = 0;
        for (int x : nums) total += x;
        int half = nums.length / 2;
        List<List<Long>> left = sumsBySize(Arrays.copyOfRange(nums, 0, half));
        List<List<Long>> right = sumsBySize(Arrays.copyOfRange(nums, half, nums.length));
        long best = -1;
        for (int k = 0; k <= half; k++) {
            List<Long> partners = right.get(half - k);
            for (long a : left.get(k)) {
                long t = total - 2 * a;
                // ceil(t / 2), which also works for negative t.
                long need = Math.floorDiv(t + 1, 2);
                int i = lowerBound(partners, need);
                for (int j = i - 1; j <= i; j++) {
                    if (j >= 0 && j < partners.size()) {
                        long gap = Math.abs(t - 2 * partners.get(j));
                        if (best < 0 || gap < best) best = gap;
                    }
                }
            }
        }
        return (int) best;
    }

    // groups.get(c) holds the sums of every subset of part that uses exactly c numbers, sorted.
    private static List<List<Long>> sumsBySize(int[] part) {
        int m = part.length;
        List<List<Long>> groups = new ArrayList<>();
        for (int c = 0; c <= m; c++) groups.add(new ArrayList<>());
        for (int mask = 0; mask < (1 << m); mask++) {
            long s = 0;
            int size = 0;
            for (int i = 0; i < m; i++) {
                if (((mask >> i) & 1) == 1) {
                    s += part[i];
                    size++;
                }
            }
            groups.get(size).add(s);
        }
        for (List<Long> g : groups) Collections.sort(g);
        return groups;
    }

    // First index whose value is at least need.
    private static int lowerBound(List<Long> xs, long need) {
        int lo = 0, hi = xs.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (xs.get(mid) < need) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
