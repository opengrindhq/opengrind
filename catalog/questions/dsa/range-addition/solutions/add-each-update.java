class Solution {
    public int[] applyRangeUpdates(int length, int[][] updates) {
        int[] arr = new int[length];
        for (int[] update : updates) {
            int start = update[0], end = update[1], inc = update[2];
            for (int i = start; i <= end; i++) {
                arr[i] += inc;
            }
        }
        return arr;
    }
}
