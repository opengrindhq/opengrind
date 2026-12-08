class Solution {
    public long minEqualizeCost(int[] a, int[] b) {
        Map<Integer, Integer> diff = new HashMap<>();
        for (int x : a) diff.merge(x, 1, Integer::sum);
        for (int y : b) diff.merge(y, -1, Integer::sum);
        long total = 0;
        for (Map.Entry<Integer, Integer> e : diff.entrySet()) {
            int d = e.getValue();
            if (d % 2 != 0) return -1;
            total += (long) Math.abs(d) / 2 * e.getKey();
        }
        return total;
    }
}
