import java.util.*;

class Solution {
    public boolean canAttendAllMeetings(int[][] intervals) {
        int[][] ordered = intervals.clone();
        Arrays.sort(ordered, (a, b) -> Integer.compare(a[0], b[0]));
        for (int i = 1; i < ordered.length; i++) {
            int prev_end = ordered[i - 1][1];
            int start = ordered[i][0];
            if (start < prev_end) return false;
        }
        return true;
    }
}
