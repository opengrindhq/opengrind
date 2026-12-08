class Solution {
    public int maxEqualPackages(int[] itemCosts) {
        Map<Integer, Integer> counts = new HashMap<>();
        int top = 0;
        for (int cost : itemCosts) {
            counts.merge(cost, 1, Integer::sum);
            top = Math.max(top, cost);
        }
        int best = 0;
        for (int target = 0; target <= 2 * top; target++) {
            int packages = counts.getOrDefault(target, 0);
            for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
                int x = entry.getKey();
                int cx = entry.getValue();
                int y = target - x;
                if (x > y || x == target || y == target) continue;
                if (x == y) packages += cx / 2;
                else packages += Math.min(cx, counts.getOrDefault(y, 0));
            }
            best = Math.max(best, packages);
        }
        return best;
    }
}
