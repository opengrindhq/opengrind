class Solution {
    public int longestRoute(int cities, int[][] routes, int start, int goal) {
        boolean[][] hasRoute = new boolean[cities][cities];
        for (int[] r : routes) hasRoute[r[0]][r[1]] = true;
        int best = 0;
        // Every order of cities to put before the goal. The list grows as we read it.
        List<List<Integer>> orders = new ArrayList<>();
        orders.add(List.of(start));
        for (int i = 0; i < orders.size(); i++) {
            List<Integer> order = orders.get(i);
            List<Integer> plan = new ArrayList<>(order);
            plan.add(goal);
            int last = plan.size() - 1;
            int reached = 0; // the position in the plan that its routes get us to
            while (reached < last && hasRoute[plan.get(reached)][plan.get(reached + 1)]) reached++;
            int count = reached == last ? plan.size() : 0;
            best = Math.max(best, count);
            for (int city = 0; city < cities; city++) {
                if (city != goal && !order.contains(city)) {
                    List<Integer> longer = new ArrayList<>(order);
                    longer.add(city);
                    orders.add(longer);
                }
            }
        }
        return best;
    }
}
