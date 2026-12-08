class Solution {
    public String smallestPalindrome(String s) {
        int n = s.length();
        char[] chars = s.substring(0, n / 2).toCharArray();
        Arrays.sort(chars);
        String left = new String(chars);
        String mid = n % 2 == 1 ? String.valueOf(s.charAt(n / 2)) : "";
        return left + mid + new StringBuilder(left).reverse().toString();
    }
}
