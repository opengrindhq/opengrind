class Solution {
    public int chalkReplacer(int[] chalk, int k) {
        long trip = 0;
        for (int use : chalk) trip += use;
        long left = k % trip;
        for (int i = 0; i < chalk.length; i++) {
            if (left < chalk[i]) return i;
            left -= chalk[i];
        }
        return -1;
    }
}
