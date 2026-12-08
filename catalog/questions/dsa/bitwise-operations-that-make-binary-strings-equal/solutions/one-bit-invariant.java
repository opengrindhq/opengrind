class Solution {
    public boolean makeStringsEqual(String s, String target) {
        if (s.equals(target)) return true;
        return s.indexOf('1') >= 0 && target.indexOf('1') >= 0;
    }
}
