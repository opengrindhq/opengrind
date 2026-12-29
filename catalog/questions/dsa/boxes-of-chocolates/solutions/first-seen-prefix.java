class Solution {
    public int maxEqualShare(int[] boxes, int k) {
        Map<Integer, Long> first = new HashMap<>();  // leftover -> the first running total that left it
        first.put(0, 0L);
        long total = 0;
        long best = -1;  // the largest total of a run that divides evenly
        for (int x : boxes) {
            total += x;
            int leftover = (int) (total % k);
            long before = first.getOrDefault(leftover, -1L);
            if (before >= 0) {
                long held = total - before;  // what the run between the two totals holds
                best = Math.max(best, held);
            } else {
                first.put(leftover, total);
            }
        }
        return best >= 0 ? (int) (best / k) : -1;
    }
}
