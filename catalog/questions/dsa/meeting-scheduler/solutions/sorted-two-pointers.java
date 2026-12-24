class Solution {
    public int[] meetingScheduler(int[][] slots1, int[][] slots2, int duration) {
        Arrays.sort(slots1, (x, y) -> Integer.compare(x[0], y[0]));
        Arrays.sort(slots2, (x, y) -> Integer.compare(x[0], y[0]));
        int i = 0, j = 0;
        while (i < slots1.length && j < slots2.length) {
            int[] first = slots1[i];
            int[] second = slots2[j];
            int start = Math.max(first[0], second[0]); // the later start
            int end = Math.min(first[1], second[1]); // the earlier end
            int length = end - start;
            if (length >= duration) {
                int[] meeting = {start, start + duration};
                return meeting;
            }
            // The slot that ends first is over before any later slot of the other person starts.
            if (first[1] < second[1]) {
                i++;
            } else {
                j++;
            }
        }
        return new int[0];
    }
}
