class Solution {
    public boolean substringInRotation(String s, String t) {
        if (t.length() > s.length()) return false;
        return (s + s).contains(t);
    }
}
