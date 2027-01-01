class Solution {
    public int[] colorTheArray(int n, int[][] queries) {
        int[] colors = new int[n];
        int[] answer = new int[queries.length];
        for (int t = 0; t < queries.length; t++) {
            int index = queries[t][0], color = queries[t][1];
            colors[index] = color;
            // One entry for each pair (j, j + 1): 1 when both cells are colored and their colors match.
            int[] matches = new int[n - 1];
            for (int j = 0; j < n - 1; j++) {
                matches[j] = colors[j] != 0 && colors[j] == colors[j + 1] ? 1 : 0;
            }
            for (int match : matches) {
                answer[t] += match;
            }
        }
        return answer;
    }
}
