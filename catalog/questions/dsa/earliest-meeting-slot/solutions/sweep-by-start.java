class Solution {
    public int earliestSlot(int[][] intervals, int duration) {
        int[][] meetings = intervals.clone();
        Arrays.sort(meetings, (a, b) -> Integer.compare(a[0], b[0]));
        int cursor = 0;
        for (int[] m : meetings) {
            if (m[0] - cursor >= duration) return cursor;
            cursor = Math.max(cursor, m[1]);
        }
        return 1440 - cursor >= duration ? cursor : -1;
    }
}
