class Solution {
    private static boolean isPalindrome(String s) {
        return s.equals(new StringBuilder(s).reverse().toString());
    }

    public String nearestPalindromic(String n) {
        long x = Long.parseLong(n);
        long d = 1;
        while (true) {
            long below = x - d;
            long above = x + d;
            String low = Long.toString(below);
            String high = Long.toString(above);
            // The smaller number first, so a tie goes to it.
            if (below >= 0 && isPalindrome(low)) return low;
            if (isPalindrome(high)) return high;
            d++;
        }
    }
}
