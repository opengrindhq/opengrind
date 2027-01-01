class Solution {
    public boolean[] connectedQueries(int[] positions, int threshold, int[][] queries) {
        int n = positions.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(positions[a], positions[b]));
        int[] group = new int[n];
        Arrays.fill(group, -1);
        int current = 0;
        group[order[0]] = current;
        for (int k = 1; k < n; k++) {
            int node = order[k];
            int left = positions[order[k - 1]];
            int right = positions[node];
            int gap = right - left;
            if (gap > threshold) current++;
            group[node] = current;
        }
        boolean[] answer = new boolean[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1];
            answer[i] = group[a] == group[b];
        }
        return answer;
    }
}
