class Solution {
    public int[] rangeMin(int[] finish_times, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int best = finish_times[left];
            for (int i = left; i <= right; i++) best = Math.min(best, finish_times[i]);
            answers[q] = best;
        }
        return answers;
    }
}
