class Solution {
    public int numOfMinutes(int n, int headId, int[] manager, int[] informTime) {
        int latest = 0;
        for (int employee = 0; employee < n; employee++) {
            int total = 0;
            int boss = employee;
            while (manager[boss] != -1) {
                boss = manager[boss];
                int wait = informTime[boss];
                total += wait;
            }
            latest = Math.max(latest, total);
        }
        return latest;
    }
}
