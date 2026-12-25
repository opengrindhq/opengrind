class Solution {
    public String breakPalindrome(String palindrome) {
        int n = palindrome.length();
        if (n == 1) return "";
        String best = null;
        for (int i = 0; i < n; i++) {
            // The smallest valid word that a change at position i can give.
            String here = null;
            for (char letter = 'a'; letter <= 'z'; letter++) {
                if (letter == palindrome.charAt(i)) continue;
                String candidate = palindrome.substring(0, i) + letter + palindrome.substring(i + 1);
                if (!isPalindrome(candidate) && (here == null || candidate.compareTo(here) < 0)) here = candidate;
            }
            if (here != null && (best == null || here.compareTo(best) < 0)) best = here;
        }
        return best != null ? best : "";
    }

    private boolean isPalindrome(String text) {
        return text.contentEquals(new StringBuilder(text).reverse());
    }
}
