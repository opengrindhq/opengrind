class Solution {
    public int[] assignTickets(int[] prices, int[] budgets) {
        List<Integer> remaining = new ArrayList<>();
        for (int price : prices) remaining.add(price);
        int[] result = new int[budgets.length];
        for (int j = 0; j < budgets.length; j++) {
            int budget = budgets[j];
            int best = -1;
            int bestIndex = -1;
            for (int i = 0; i < remaining.size(); i++) {
                int price = remaining.get(i);
                if (price <= budget && price > best) {
                    best = price;
                    bestIndex = i;
                }
            }
            result[j] = best;  // still -1 when no unsold ticket fits
            if (bestIndex != -1) remaining.remove(bestIndex);
        }
        return result;
    }
}
