class Solution {
    public boolean isCovered(int[][] ranges, int left, int right) {
        for (int value = left; value <= right; value++) {
            boolean covered = false;
            for (int[] range : ranges) {
                int start = range[0], end = range[1];
                if (start <= value && value <= end) {
                    covered = true;
                    break;
                }
            }
            if (!covered) {
                return false;
            }
        }
        return true;
    }
}
