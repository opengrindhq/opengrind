class Solution {
    public boolean isMirror(String s) {
        String mirror = "AHIMOTUVWXY"; // the letters that look the same in a mirror
        int left = 0, right = s.length() - 1;
        while (left <= right) {
            char first = s.charAt(left), last = s.charAt(right);
            if (mirror.indexOf(first) < 0 || first != last) return false;
            left++;
            right--;
        }
        return true;
    }
}
