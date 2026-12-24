class Solution {
    public int[] canSeePersonsCount(int[] heights) {
        int n = heights.length;
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            int seen = 0;
            int tallestBetween = 0;
            for (int j = i + 1; j < n; j++) {
                int viewer = heights[i];
                int other = heights[j];
                int shorter = Math.min(viewer, other);
                boolean visible = shorter > tallestBetween;  // everyone between must be shorter than both
                if (visible) seen++;
                tallestBetween = Math.max(tallestBetween, other);
            }
            answer[i] = seen;
        }
        return answer;
    }
}
