class Solution {
    public int[] findConflictingMeetings(int[][] meetings) {
        int n = meetings.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(meetings[a][0], meetings[b][0]));
        int[] ans = new int[n];
        Arrays.fill(ans, -1);
        int best = -1;
        for (int p = 0; p < n; p++) {
            int i = order[p];
            int s = meetings[i][0], e = meetings[i][1];
            if (best != -1 && meetings[best][1] > s) ans[i] = best;
            if (best == -1 || e > meetings[best][1]) best = i;
            if (ans[i] == -1 && p + 1 < n && meetings[order[p + 1]][0] < e) ans[i] = order[p + 1];
        }
        return ans;
    }
}
