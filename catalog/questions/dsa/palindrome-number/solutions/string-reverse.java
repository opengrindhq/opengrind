class Solution {
    public boolean isPalindrome(int x) {
        String text = Integer.toString(x);
        String backwards = new StringBuilder(text).reverse().toString();
        return text.equals(backwards);
    }
}
