class Solution {
    public boolean canBeValid(String s, String locked) {
        int n = s.length();
        if (n % 2 == 1) return false;
        int low = 0, high = 0;
        for (int i = 0; i < n; i++) {
            if (locked.charAt(i) == '1') {
                int step = s.charAt(i) == '(' ? 1 : -1;
                low += step;
                high += step;
            } else {
                // A free bracket can close (-1) or open (+1).
                low -= 1;
                high += 1;
            }
            if (high < 0) return false;
            // Counts below zero are not reachable, so the lowest usable count is zero.
            low = Math.max(low, 0);
        }
        return low == 0;
    }
}
