class Solution {
    public int[] minInterval(int[][] intervals, int[] queries) {
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int q = queries[i];
            int best = -1;
            for (int[] interval : intervals) {
                int left = interval[0], right = interval[1];
                if (left <= q && q <= right) {
                    int size = right - left + 1;
                    if (best == -1 || size < best) best = size;
                }
            }
            answers[i] = best;
        }
        return answers;
    }
}
