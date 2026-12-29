class Solution {
    public int longestPalindrome(String s, String t) {
        int[] startsInS = palindromesAt(s)[0];
        int[] endsInT = palindromesAt(t)[1];
        int n = s.length(), m = t.length();
        int best = 0;
        // The joined word begins at s[i] and finishes at t[j].
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int left = i, right = j;
                while (left < n && right >= 0 && s.charAt(left) == t.charAt(right)) {
                    left++;
                    right--;
                }
                int pairs = left - i;
                // What is left for the middle comes from one string alone.
                int fromS = left < n ? startsInS[left] : 0;
                int fromT = right >= 0 ? endsInT[right] : 0;
                int middle = Math.max(fromS, fromT);
                int length = 2 * pairs + middle;
                best = Math.max(best, length);
            }
        }
        return best;
    }

    // The longest palindrome that starts at each letter, and the longest that ends at each letter.
    private static int[][] palindromesAt(String text) {
        int n = text.length();
        int[] starting = new int[n];
        int[] ending = new int[n];
        for (int center = 0; center < 2 * n - 1; center++) { // each letter, and each gap between two letters
            int left = center / 2;
            int right = left + center % 2;
            while (left >= 0 && right < n && text.charAt(left) == text.charAt(right)) {
                int length = right - left + 1;
                starting[left] = Math.max(starting[left], length);
                ending[right] = Math.max(ending[right], length);
                left--;
                right++;
            }
        }
        return new int[][] {starting, ending};
    }
}
