class Solution {
    public int maxVacationDays(int[][] flights, int[][] days) {
        return bestFrom(flights, days, 0, 0);
    }

    // The most vacation days from this week to the end, standing in `city` on its Monday.
    private int bestFrom(int[][] flights, int[][] days, int city, int week) {
        int n = days.length, k = days[0].length;
        if (week == k) return 0;
        List<Integer> totals = new ArrayList<>();
        for (int there = 0; there < n; there++) {
            if (there == city || flights[city][there] == 1) {
                int gain = days[there][week];
                int rest = bestFrom(flights, days, there, week + 1);
                totals.add(gain + rest);
            }
        }
        int best = Collections.max(totals);
        return best;
    }
}
