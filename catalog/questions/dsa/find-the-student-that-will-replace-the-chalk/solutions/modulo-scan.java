class Solution {
    public int chalkReplacer(int[] chalk, int k) {
        long total = 0;
        for (int use : chalk) total += use;
        long left = k % total;
        for (int i = 0; i < chalk.length; i++) {
            if (left < chalk[i]) return i;
            left -= chalk[i];
        }
        return -1;
    }
}
