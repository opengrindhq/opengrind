class Solution {
    public int maxYSum(int[] x, int[] y) {
        Map<Integer, Integer> best = new HashMap<>(); // x-value -> largest y seen with it
        for (int i = 0; i < x.length; i++) {
            int key = x[i], value = y[i];
            Integer old = best.get(key);
            if (old == null || value > old) best.put(key, value);
        }

        if (best.size() < 3) return -1;
        List<Integer> values = new ArrayList<>(best.values());
        values.sort(Collections.reverseOrder());
        int total = 0;
        for (int rank = 0; rank < 3; rank++) total += values.get(rank);
        return total;
    }
}
