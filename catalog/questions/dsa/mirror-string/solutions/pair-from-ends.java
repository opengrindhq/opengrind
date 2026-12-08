class Solution {
    public boolean isMirror(String s) {
        String mirror = "AHIMOTUVWXY";
        int left = 0, right = s.length() - 1;
        while (left <= right) {
            if (mirror.indexOf(s.charAt(left)) < 0 || s.charAt(left) != s.charAt(right)) return false;
            left++;
            right--;
        }
        return true;
    }
}
