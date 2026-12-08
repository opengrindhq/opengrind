class Solution {
    public String shortestPalindrome(String s) {
        // The separator is not a letter, so no match can run across the join.
        String t = s + "#" + new StringBuilder(s).reverse().toString();
        int n = t.length();
        int[] fail = new int[n];
        int k = 0;
        for (int i = 1; i < n; i++) {
            while (k > 0 && t.charAt(i) != t.charAt(k)) k = fail[k - 1];
            if (t.charAt(i) == t.charAt(k)) k++;
            fail[i] = k;
        }
        // k letters of s form a palindrome at the front; mirror the leftover tail onto the front.
        String tail = s.substring(k);
        return new StringBuilder(tail).reverse().toString() + s;
    }
}
