class Solution {
    public int makeArrayIncreasing(int[] arr1, int[] arr2) {
        TreeSet<Integer> values = new TreeSet<>();
        for (int v : arr2) {
            values.add(v);
        }
        // cheapest.get(last) is the fewest changes so far, when the array ends with the value last.
        Map<Integer, Integer> cheapest = new HashMap<>();
        cheapest.put(-1, 0);
        for (int x : arr1) {
            Map<Integer, Integer> after = new HashMap<>();
            for (Map.Entry<Integer, Integer> entry : cheapest.entrySet()) {
                int last = entry.getKey();
                int ops = entry.getValue();
                if (x > last) {
                    after.merge(x, ops, Math::min);
                }
                Integer next = values.higher(last);
                if (next != null) {
                    after.merge(next, ops + 1, Math::min);
                }
            }
            cheapest = after;
            if (cheapest.isEmpty()) {
                return -1;
            }
        }
        int best = Integer.MAX_VALUE;
        for (int ops : cheapest.values()) {
            best = Math.min(best, ops);
        }
        return best;
    }
}
