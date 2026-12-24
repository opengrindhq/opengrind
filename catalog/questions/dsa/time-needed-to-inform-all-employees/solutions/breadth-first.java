class Solution {
    public int numOfMinutes(int n, int headId, int[] manager, int[] informTime) {
        List<List<Integer>> reports = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            reports.add(new ArrayList<>());
        }
        for (int employee = 0; employee < n; employee++) {
            if (manager[employee] != -1) {
                reports.get(manager[employee]).add(employee);
            }
        }
        int latest = 0;
        Deque<int[]> pending = new ArrayDeque<>();
        pending.add(new int[]{headId, 0});
        while (!pending.isEmpty()) {
            int[] item = pending.poll();
            int boss = item[0];
            int heard = item[1];
            latest = Math.max(latest, heard);
            int wait = informTime[boss];
            int passedOn = heard + wait;
            for (int report : reports.get(boss)) {
                pending.add(new int[]{report, passedOn});
            }
        }
        return latest;
    }
}
