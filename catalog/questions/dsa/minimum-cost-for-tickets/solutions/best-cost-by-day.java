class Solution {
    public int mincostTickets(int[] days, int[] costs) {
        int last = days[days.length - 1];
        boolean[] travel = new boolean[last + 1];
        for (int day : days) {
            travel[day] = true;
        }
        int[] best = new int[last + 1];
        for (int day = 1; day <= last; day++) {
            if (!travel[day]) {
                best[day] = best[day - 1];
                continue;
            }
            // A pass that ends today leaves only the days before it to pay for. Before day 1 there is nothing to pay.
            int beforeDay = day - 1;
            int beforeWeek = Math.max(0, day - 7);
            int beforeMonth = Math.max(0, day - 30);
            int withDay = best[beforeDay] + costs[0];
            int withWeek = best[beforeWeek] + costs[1];
            int withMonth = best[beforeMonth] + costs[2];
            int cheapest = Math.min(withDay, Math.min(withWeek, withMonth));
            best[day] = cheapest;
        }
        return best[last];
    }
}
