class Solution {
    public int minGroups(int[][] intervals) {
        int n = intervals.length;
        int[] starts = new int[n];
        int[] ends = new int[n];
        for (int i = 0; i < n; i++) {
            starts[i] = intervals[i][0];
            ends[i] = intervals[i][1];
        }
        Arrays.sort(starts);
        Arrays.sort(ends);

        int s = 0, e = 0;
        int cur = 0, ans = 0;
        while (s < n) {
            int start = starts[s], end = ends[e];
            if (start <= end) { // at a tie the start goes first
                cur++;
                if (cur > ans) {
                    ans = cur;
                }
                s++;
            } else {
                cur--;
                e++;
            }
        }
        return ans;
    }
}
