class Solution {
    public int maxEqualShare(int[] boxes, int k) {
        Map<Integer, Long> first = new HashMap<>();
        first.put(0, 0L);
        long total = 0, best = -1;
        for (int x : boxes) {
            total += x;
            int r = (int) (total % k);
            if (first.containsKey(r)) {
                best = Math.max(best, total - first.get(r));
            } else {
                first.put(r, total);
            }
        }
        return best >= 0 ? (int) (best / k) : -1;
    }
}
