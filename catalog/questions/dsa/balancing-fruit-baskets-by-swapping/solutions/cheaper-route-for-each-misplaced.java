class Solution {
    public long minCost(int[] basket1, int[] basket2) {
        Map<Integer, Integer> diff = new TreeMap<>();
        for (int c : basket1) diff.merge(c, 1, Integer::sum);
        for (int c : basket2) diff.merge(c, -1, Integer::sum);
        List<Integer> misplaced = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : diff.entrySet()) {
            int d = entry.getValue();
            if (d % 2 != 0) return -1;
            for (int t = 0; t < Math.abs(d) / 2; t++) misplaced.add(entry.getKey());
        }
        long cheapest = Math.min(Arrays.stream(basket1).min().getAsInt(), Arrays.stream(basket2).min().getAsInt());
        long detour = 2 * cheapest;
        Collections.sort(misplaced);
        // Every swap settles two misplaced fruits, so only the cheaper half is ever paid for.
        int swaps = misplaced.size() / 2;
        long total = 0;
        for (int i = 0; i < swaps; i++) {
            long price = Math.min(misplaced.get(i), detour);
            total += price;
        }
        return total;
    }
}
