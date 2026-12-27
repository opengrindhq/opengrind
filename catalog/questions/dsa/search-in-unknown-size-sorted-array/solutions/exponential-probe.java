class Solution {
    private Integer at(int[] values, int i) {
        try {
            return values[i];
        } catch (ArrayIndexOutOfBoundsException e) {
            return null;
        }
    }

    public int containsValue(int[] values, int k) {
        Integer first = at(values, 0);
        if (first == k) return 1;
        if (first > k) return 0;
        int lo = 0, hi = 1;
        while (true) {
            Integer value = at(values, hi);
            if (value == null || value >= k) break;
            lo = hi;
            hi *= 2;
        }
        while (hi - lo > 1) {
            int mid = (lo + hi) / 2;
            Integer value = at(values, mid);
            if (value != null && value < k) lo = mid;
            else hi = mid;
        }
        Integer last = at(values, hi);
        return (last != null && last == k) ? 1 : 0;
    }
}
