class Solution {
    private boolean isPalindrome(String piece) {
        int left = 0, right = piece.length() - 1;
        while (left < right) {
            if (piece.charAt(left) != piece.charAt(right)) return false;
            left++;
            right--;
        }
        return true;
    }

    public String longestPalindrome(String s) {
        int n = s.length(), bestStart = 0, bestLength = 1;
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                String piece = s.substring(start, end);
                if (isPalindrome(piece) && piece.length() > bestLength) {
                    bestStart = start;
                    bestLength = piece.length();
                }
            }
        }
        return s.substring(bestStart, bestStart + bestLength);
    }
}
