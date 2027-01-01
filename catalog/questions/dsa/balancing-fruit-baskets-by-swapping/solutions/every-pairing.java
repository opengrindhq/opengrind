class Solution {
    private List<Integer> fromFirst = new ArrayList<>();
    private List<Integer> order = new ArrayList<>();
    private long detour;
    private long best = Long.MAX_VALUE;

    public long minCost(int[] basket1, int[] basket2) {
        Map<Integer, Integer> count1 = new HashMap<>(), count2 = new HashMap<>();
        for (int cost : basket1) count1.merge(cost, 1, Integer::sum);
        for (int cost : basket2) count2.merge(cost, 1, Integer::sum);
        Set<Integer> costs = new TreeSet<>(count1.keySet());
        costs.addAll(count2.keySet());
        int cheapest = Integer.MAX_VALUE;
        for (int cost : costs) {
            int inFirst = count1.getOrDefault(cost, 0), inSecond = count2.getOrDefault(cost, 0);
            if ((inFirst + inSecond) % 2 != 0) return -1;
            int half = (inFirst + inSecond) / 2;
            for (int t = half; t < inFirst; t++) fromFirst.add(cost);
            for (int t = half; t < inSecond; t++) order.add(cost);
            cheapest = Math.min(cheapest, cost);
        }
        detour = 2L * cheapest;
        arrange(0);
        return best;
    }

    // Puts each fruit still free at position `at`, then arranges the rest.
    private void arrange(int at) {
        if (at == order.size()) {
            long total = 0;
            for (int i = 0; i < at; i++) {
                total += Math.min(Math.min(fromFirst.get(i), order.get(i)), detour);
            }
            best = Math.min(best, total);
            return;
        }
        for (int j = at; j < order.size(); j++) {
            Collections.swap(order, at, j);
            arrange(at + 1);
            Collections.swap(order, at, j);
        }
    }
}
