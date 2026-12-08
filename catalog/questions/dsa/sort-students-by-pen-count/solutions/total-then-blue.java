class Solution {
    public int[][] sortPairs(int[][] pairs) {
        Arrays.sort(pairs, (a, b) -> {
            int ta = a[0] + a[1], tb = b[0] + b[1];
            if (ta != tb) return Integer.compare(ta, tb);
            return Integer.compare(b[0], a[0]);
        });
        return pairs;
    }
}
