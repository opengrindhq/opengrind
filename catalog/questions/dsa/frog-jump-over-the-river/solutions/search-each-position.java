class Solution {
    public int frogRiverCross(int[] leaves, int target) {
        int latest = 0;
        for (int position = 1; position <= target; position++) {
            int first = -1; // the second the first leaf lands on this position
            for (int second = 0; second < leaves.length; second++) {
                if (leaves[second] == position) {
                    first = second;
                    break;
                }
            }
            if (first == -1) return -1;
            latest = Math.max(latest, first);
        }
        return latest;
    }
}
