class Solution {
    public int earliestSlot(int[][] intervals, int duration) {
        int[][] meetings = intervals.clone();
        Arrays.sort(meetings, (a, b) -> Integer.compare(a[0], b[0]));
        int cursor = 0; // every start before this one has been ruled out
        for (int[] meeting : meetings) {
            int start = meeting[0], end = meeting[1];
            int gap = start - cursor; // the free time before this meeting, below 0 when they overlap
            if (gap >= duration) return cursor;
            cursor = Math.max(cursor, end);
        }
        int rest = 1440 - cursor; // the free time after the last meeting
        return rest >= duration ? cursor : -1;
    }
}
