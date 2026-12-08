class Solution {
    public int maximumLength(int[] nums) {
        Map<Long, Integer> count = new HashMap<>();
        for (int v : nums) count.merge((long) v, 1, Integer::sum);
        int best = 0;
        if (count.containsKey(1L)) {
            int ones = count.get(1L);
            best = ones % 2 == 1 ? ones : ones - 1;
        }
        for (long base : count.keySet()) {
            if (base == 1) continue;
            int length = 0;
            long top = base;
            while (count.getOrDefault(top, 0) >= 2) {
                length += 2;
                top = top * top;
            }
            length += count.getOrDefault(top, 0) == 1 ? 1 : -1;
            best = Math.max(best, length);
        }
        return best;
    }
}
