class Solution {
    public boolean validPalindrome(String s) {
        if (s.equals(new StringBuilder(s).reverse().toString())) {
            return true;
        }
        for (int i = 0; i < s.length(); i++) {
            String rest = s.substring(0, i) + s.substring(i + 1);
            String backwards = new StringBuilder(rest).reverse().toString();
            if (rest.equals(backwards)) {
                return true;
            }
        }
        return false;
    }
}
