class Solution {
    public boolean isPalindrome(String s) {
        int left = 0, right = s.length() - 1;
        while (left < right) {
            char first = Character.toLowerCase(s.charAt(left)), last = Character.toLowerCase(s.charAt(right));
            if (!Character.isLetterOrDigit(first)) {
                left++; // only this end moves: the other hasn't met its partner yet
            } else if (!Character.isLetterOrDigit(last)) {
                right--;
            } else if (first != last) {
                return false;
            } else {
                left++;
                right--;
            }
        }
        return true;
    }
}
