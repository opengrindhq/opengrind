class Solution {
    public boolean isCovered(int[][] ranges, int left, int right) {
        int[] marks = new int[52];
        for (int[] range : ranges) {
            int start = range[0], end = range[1];
            marks[start]++;
            int after = end + 1;
            marks[after]--;
        }
        int running = 0;
        for (int value = 1; value <= right; value++) {
            running += marks[value];
            if (value >= left && running <= 0) {
                return false;
            }
        }
        return true;
    }
}
