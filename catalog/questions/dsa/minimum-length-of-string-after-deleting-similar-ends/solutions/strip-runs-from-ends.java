class Solution {
    public int minimumLength(String s) {
        int left = 0, right = s.length() - 1;
        while (left < right && s.charAt(left) == s.charAt(right)) {
            char mark = s.charAt(left);
            while (left <= right && s.charAt(left) == mark) left++;
            while (left <= right && s.charAt(right) == mark) right--;
        }
        return Math.max(0, right - left + 1);
    }
}
