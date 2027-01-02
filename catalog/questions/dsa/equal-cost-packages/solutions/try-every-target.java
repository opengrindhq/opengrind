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
            int packages = 0;
            for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
                int cost = entry.getKey();
                int copies = entry.getValue();
                int partner = target - cost;
                int made;
                if (cost == target) made = copies; // each one is a package alone
                else if (cost == 0 || partner < cost || !counts.containsKey(partner)) continue; // no pair here, or counted from its smaller cost
                else if (partner == cost) made = copies / 2;
                else made = Math.min(copies, counts.get(partner));
                packages += made;
            }
            best = Math.max(best, packages);
        }
        return best;
    }
}
