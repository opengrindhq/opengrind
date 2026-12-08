class Solution {
    public int minRooms(int[][] intervals) {
        int n = intervals.length;
        int[] starts = new int[n];
        int[] ends = new int[n];
        for (int i = 0; i < n; i++) {
            starts[i] = intervals[i][0];
            ends[i] = intervals[i][1];
        }
        Arrays.sort(starts);
        Arrays.sort(ends);
        int busy = 0, best = 0, i = 0, j = 0;
        while (i < n) {
            if (starts[i] < ends[j]) {
                busy++;
                best = Math.max(best, busy);
                i++;
            } else {
                busy--;
                j++;
            }
        }
        return best;
    }
}
