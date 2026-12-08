class Solution {
    public String makeSmallestPalindrome(String s) {
        char[] chars = s.toCharArray();
        int i = 0, j = chars.length - 1;
        while (i < j) {
            char smaller = chars[i] < chars[j] ? chars[i] : chars[j];
            chars[i] = smaller;
            chars[j] = smaller;
            i++;
            j--;
        }
        return new String(chars);
    }
}
