class Solution {
    public boolean rotateString(String s, String goal) {
        // Every shift of s is a piece of s + s, so one search covers them all.
        return s.length() == goal.length() && (s + s).contains(goal);
    }
}
