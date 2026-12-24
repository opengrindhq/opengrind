class Solution {
    public int[] assignBikes(int[][] workers, int[][] bikes) {
        int n = workers.length, m = bikes.length;
        // Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
        List<List<int[]>> groups = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int across = Math.abs(workers[i][0] - bikes[j][0]);
                int up = Math.abs(workers[i][1] - bikes[j][1]);
                int distance = across + up;
                while (groups.size() <= distance) groups.add(new ArrayList<>());
                groups.get(distance).add(new int[] {i, j});
            }
        }
        int[] answer = new int[n];
        Arrays.fill(answer, -1);
        boolean[] used = new boolean[m];
        int left = n;
        for (int d = 0; d < groups.size(); d++) {
            for (int[] pair : groups.get(d)) {
                int worker = pair[0], bike = pair[1];
                boolean workerFree = answer[worker] == -1;
                boolean bikeFree = !used[bike];
                if (workerFree && bikeFree) {
                    answer[worker] = bike;
                    used[bike] = true;
                    left--;
                }
            }
            if (left == 0) break;
        }
        return answer;
    }
}
