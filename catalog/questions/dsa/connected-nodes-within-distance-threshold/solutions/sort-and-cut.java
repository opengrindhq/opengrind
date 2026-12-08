class Solution {
    public boolean[] connectedQueries(int[] positions, int threshold, int[][] queries) {
        int n = positions.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(positions[a], positions[b]));
        int[] group = new int[n];
        for (int k = 1; k < n; k++) {
            int gap = positions[order[k]] - positions[order[k - 1]];
            group[order[k]] = group[order[k - 1]] + (gap > threshold ? 1 : 0);
        }
        boolean[] answer = new boolean[queries.length];
        for (int i = 0; i < queries.length; i++) answer[i] = group[queries[i][0]] == group[queries[i][1]];
        return answer;
    }
}
