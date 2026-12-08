class Solution {
    public int[] assignBikes(int[][] workers, int[][] bikes) {
        int n = workers.length, m = bikes.length;
        // Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
        List<List<int[]>> groups = new ArrayList<>();
        for (int d = 0; d < 2000; d++) {
            groups.add(new ArrayList<>());
        }
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int d = Math.abs(workers[i][0] - bikes[j][0]) + Math.abs(workers[i][1] - bikes[j][1]);
                groups.get(d).add(new int[] {i, j});
            }
        }
        int[] answer = new int[n];
        Arrays.fill(answer, -1);
        boolean[] used = new boolean[m];
        int left = n;
        for (List<int[]> group : groups) {
            for (int[] p : group) {
                if (answer[p[0]] == -1 && !used[p[1]]) {
                    answer[p[0]] = p[1];
                    used[p[1]] = true;
                    left--;
                }
            }
            if (left == 0) break;
        }
        return answer;
    }
}
