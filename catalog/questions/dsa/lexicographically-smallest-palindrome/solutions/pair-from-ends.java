class Solution {
    public String makeSmallestPalindrome(String s) {
        char[] chars = s.toCharArray();
        int i = 0, j = chars.length - 1;
        while (i < j) {
            char left = chars[i], right = chars[j];
            char smaller = left < right ? left : right;
            chars[i] = smaller;
            chars[j] = smaller;
            i++;
            j--;
        }
        return new String(chars);
    }
}
