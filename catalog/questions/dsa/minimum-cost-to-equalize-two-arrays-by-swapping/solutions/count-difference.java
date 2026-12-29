class Solution {
    public long minEqualizeCost(int[] a, int[] b) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : a) counts.merge(x, 1, Integer::sum);
        for (int y : b) counts.merge(y, -1, Integer::sum);
        long total = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey(), diff = entry.getValue();
            if (diff % 2 != 0) return -1;
            int gap = Math.abs(diff);
            int crossing = gap / 2;
            long cost = (long) crossing * value;
            total += cost;
        }
        return total;
    }
}
