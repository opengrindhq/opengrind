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
            int end = i - 1;
            int left = start, right = end;
            boolean isPal = true;
            while (left < right) {
                char first = Character.toLowerCase(s.charAt(left));
                char last = Character.toLowerCase(s.charAt(right));
                if (first != last) {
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
