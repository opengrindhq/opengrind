class Solution {
    public int frogRiverCross(int[] leaves, int target) {
        boolean[] covered = new boolean[target + 1];
        int remaining = target;
        for (int second = 0; second < leaves.length; second++) {
            int position = leaves[second];
            if (position >= 1 && position <= target && !covered[position]) {
                covered[position] = true;
                remaining--;
                if (remaining == 0) return second;
            }
        }
        return -1;
    }
}
