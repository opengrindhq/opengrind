class Solution {
    public int[] findRightInterval(int[][] intervals) {
        int n = intervals.length;
        // Indices sorted by start, so the starts are in order and each one keeps its original index.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> intervals[a][0] - intervals[b][0]);
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            int end = intervals[i][1];
            // Binary search for the first start at or after this end.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (intervals[order[mid]][0] < end) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            answer[i] = lo < n ? order[lo] : -1;
        }
        return answer;
    }
}
