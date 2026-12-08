class Solution {
    public int countPalindromeWords(String s) {
        int count = 0;
        int i = 0, n = s.length();
        while (i < n) {
            if (Character.isWhitespace(s.charAt(i))) {
                i++;
                continue;
            }
            int start = i;
            while (i < n && !Character.isWhitespace(s.charAt(i))) {
                i++;
            }
            int left = start, right = i - 1;
            boolean isPal = true;
            while (left < right) {
                if (Character.toLowerCase(s.charAt(left)) != Character.toLowerCase(s.charAt(right))) {
                    isPal = false;
                    break;
                }
                left++;
                right--;
            }
            if (isPal) {
                count++;
            }
        }
        return count;
    }
}
