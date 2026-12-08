class Solution {
    public int maxYSum(int[] x, int[] y) {
        Map<Integer, Integer> best = new HashMap<>();
        for (int i = 0; i < x.length; i++) {
            best.merge(x[i], y[i], Math::max);
        }
        if (best.size() < 3) return -1;
        List<Integer> values = new ArrayList<>(best.values());
        values.sort(Collections.reverseOrder());
        return values.get(0) + values.get(1) + values.get(2);
    }
}
