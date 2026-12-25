class Solution {
    public String firstPalindrome(String[] words) {
        for (String word : words) {
            String backwards = new StringBuilder(word).reverse().toString();
            if (word.equals(backwards)) return word;
        }
        return "";
    }
}
