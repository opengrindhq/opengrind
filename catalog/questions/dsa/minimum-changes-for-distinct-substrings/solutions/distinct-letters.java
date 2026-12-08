class Solution {
    public int minChanges(String s) {
        if (s.length() > 26) return -1;
        return s.length() - (int) s.chars().distinct().count();
    }
}
