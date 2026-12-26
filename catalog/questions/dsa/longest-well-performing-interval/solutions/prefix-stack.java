class Solution {
    public int longestWellPerforming(int[] hours) {
        int n = hours.length;
        // score[i] is tiring minus restful days among the first i days.
        int[] score = new int[n + 1];
        for (int d = 0; d < n; d++) {
            score[d + 1] = score[d] + (hours[d] > 8 ? 1 : -1);
        }
        // A start is only worth keeping if its score is lower than every score before it.
        int[] starts = new int[n + 1];
        int top = 0;
        starts[top++] = 0;
        for (int i = 1; i <= n; i++) {
            if (score[i] < score[starts[top - 1]]) {
                starts[top++] = i;
            }
        }
        int best = 0;
        // From the last end back, the first end above a start is its farthest one, so that start is done.
        for (int j = n; j >= 0; j--) {
            while (top > 0 && score[j] > score[starts[top - 1]]) {
                int start = starts[--top];
                int length = j - start;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
