class Solution {
    public int[] xorQueries(int[] arr, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int value = 0;
            for (int i = left; i <= right; i++) {
                value ^= arr[i];
            }
            answers[q] = value;
        }
        return answers;
    }
}
