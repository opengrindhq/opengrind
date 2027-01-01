class Solution {
    public boolean[] connectedQueries(int[] positions, int threshold, int[][] queries) {
        int n = positions.length;
        int[] group = new int[n];
        Arrays.fill(group, -1);
        int groups = 0;
        for (int start = 0; start < n; start++) {
            if (group[start] != -1) continue;
            group[start] = groups;
            List<Integer> waiting = new ArrayList<>();
            waiting.add(start);
            while (!waiting.isEmpty()) {
                int node = waiting.remove(waiting.size() - 1);
                int here = positions[node];
                List<Integer> found = new ArrayList<>();
                for (int other = 0; other < n; other++) {
                    int distance = Math.abs(positions[other] - here);
                    if (distance <= threshold && group[other] == -1) {
                        group[other] = groups;
                        found.add(other);
                    }
                }
                waiting.addAll(found);
            }
            groups++;
        }
        boolean[] answer = new boolean[queries.length];
        for (int i = 0; i < queries.length; i++) answer[i] = group[queries[i][0]] == group[queries[i][1]];
        return answer;
    }
}
