class Solution {
    public int getLargestOutlier(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        long total = 0;
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
            total += x;
        }
        boolean found = false;
        long best = 0;
        for (Map.Entry<Integer, Integer> e : counts.entrySet()) {
            long t = e.getKey();
            long outlier = total - 2 * t;
            if (outlier < Integer.MIN_VALUE || outlier > Integer.MAX_VALUE) continue;
            if (!counts.containsKey((int) outlier)) continue;
            if (outlier == t && e.getValue() < 2) continue;
            if (!found || outlier > best) {
                best = outlier;
                found = true;
            }
        }
        return (int) best;
    }
}
