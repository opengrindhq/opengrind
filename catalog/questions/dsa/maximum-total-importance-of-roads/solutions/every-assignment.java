class Solution {
    private int[][] roads;
    private int[] values;
    private boolean[] used;
    private long best = 0;

    public long maximumImportance(int n, int[][] roads) {
        this.roads = roads;
        values = new int[n];
        used = new boolean[n + 1];
        assign(0);
        return best;
    }

    private void assign(int city) {
        if (city == values.length) {
            long total = 0;
            for (int[] road : roads) total += values[road[0]] + values[road[1]];
            best = Math.max(best, total);
            return;
        }
        for (int value = 1; value <= values.length; value++) {
            if (used[value]) continue;
            used[value] = true;
            values[city] = value;
            assign(city + 1);
            used[value] = false;
        }
    }
}
