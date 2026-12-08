class Solution {
    public int maxOverlappingInWindow(int[][] intervals, int k) {
        int[][] marks = new int[2 * intervals.length][];
        for (int i = 0; i < intervals.length; i++) {
            marks[2 * i] = new int[]{intervals[i][0] - k, 1};
            marks[2 * i + 1] = new int[]{intervals[i][1] + 1, -1};
        }
        Arrays.sort(marks, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int best = 0, current = 0;
        for (int[] mark : marks) {
            current += mark[1];
            best = Math.max(best, current);
        }
        return best;
    }
}
