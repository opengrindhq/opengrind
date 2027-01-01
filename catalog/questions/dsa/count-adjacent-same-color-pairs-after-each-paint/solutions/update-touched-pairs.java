class Solution {
    public int[] colorTheArray(int n, int[][] queries) {
        int[] colors = new int[n];
        int samePairs = 0;
        int[] answer = new int[queries.length];
        for (int t = 0; t < queries.length; t++) {
            int index = queries[t][0], color = queries[t][1];
            // Only the pairs that touch the painted cell can change: at most two.
            int lost = matched(colors, index - 1) + matched(colors, index);
            colors[index] = color;
            int gained = matched(colors, index - 1) + matched(colors, index);
            samePairs += gained - lost;
            answer[t] = samePairs;
        }
        return answer;
    }

    // 1 when cells j and j + 1 both exist, both are colored and their colors match.
    private static int matched(int[] colors, int j) {
        return (j >= 0 && j < colors.length - 1 && colors[j] != 0 && colors[j] == colors[j + 1]) ? 1 : 0;
    }
}
