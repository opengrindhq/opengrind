class Solution {
    public int[] maxGeneticDifference(int[] parents, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int qi = 0; qi < queries.length; qi++) {
            int node = queries[qi][0];
            int val = queries[qi][1];
            int best = 0;
            int climb = node;
            while (climb != -1) {
                int p = climb;
                int diff = val ^ p;
                best = Math.max(best, diff);
                climb = parents[p];
            }
            answers[qi] = best;
        }
        return answers;
    }
}
