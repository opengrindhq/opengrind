class Solution {
    public boolean rotateString(String s, String goal) {
        int n = s.length();
        if (goal.length() != n) return false;
        for (int k = 0; k < n; k++) {
            // Shift k: the first k letters have moved behind the rest.
            String front = s.substring(0, k);
            String rest = s.substring(k);
            String shift = rest + front;
            if (shift.equals(goal)) return true;
        }
        return false;
    }
}
