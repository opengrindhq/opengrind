class Solution {
    public int minCostToMakeValid(String s) {
        if (s.length() % 2 == 1) {
            return -1;
        }
        int openers = 0, closers = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '{') {
                openers++;
            } else if (openers > 0) {
                openers--;
            } else {
                closers++;
            }
        }
        int closerFlips = (closers + 1) / 2;
        int openerFlips = (openers + 1) / 2;
        return closerFlips + openerFlips;
    }
}
