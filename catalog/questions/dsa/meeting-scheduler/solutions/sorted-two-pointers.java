class Solution {
    public int[] meetingScheduler(int[][] slots1, int[][] slots2, int duration) {
        Arrays.sort(slots1, (x, y) -> Integer.compare(x[0], y[0]));
        Arrays.sort(slots2, (x, y) -> Integer.compare(x[0], y[0]));
        int i = 0, j = 0;
        while (i < slots1.length && j < slots2.length) {
            int lo = Math.max(slots1[i][0], slots2[j][0]);
            int hi = Math.min(slots1[i][1], slots2[j][1]);
            if (hi - lo >= duration) {
                return new int[]{lo, lo + duration};
            }
            if (slots1[i][1] < slots2[j][1]) {
                i++;
            } else {
                j++;
            }
        }
        return new int[0];
    }
}
