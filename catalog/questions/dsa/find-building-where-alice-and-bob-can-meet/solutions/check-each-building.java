class Solution {
    public int[] leftmostBuildingQueries(int[] heights, int[][] queries) {
        int n = heights.length;
        int[] answers = new int[queries.length];
        for (int qi = 0; qi < queries.length; qi++) {
            int a = queries[qi][0], b = queries[qi][1];
            int answer = -1;
            for (int j = 0; j < n; j++) {
                boolean reachesA = a == j || (a < j && heights[a] < heights[j]);
                boolean reachesB = b == j || (b < j && heights[b] < heights[j]);
                if (reachesA && reachesB) {
                    answer = j;
                    break;
                }
            }
            answers[qi] = answer;
        }
        return answers;
    }
}
