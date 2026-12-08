class Solution {
    public boolean isCovered(int[][] ranges, int left, int right) {
        int[] marks = new int[52];
        for (int[] range : ranges) {
            marks[range[0]]++;
            marks[range[1] + 1]--;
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
