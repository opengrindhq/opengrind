class Solution {
    public int minCut(String s) {
        int n = s.length();
        // cuts[r] is the fewest cuts that split the first r + 1 letters into palindromes.
        int[] cuts = new int[n];
        for (int r = 0; r < n; r++) {
            cuts[r] = r;
        }
        for (int center = 0; center < n; center++) {
            for (int side = 0; side < 2; side++) {  // the letter itself, then the gap after it
                int left = center, right = center + side;
                while (left >= 0 && right < n && s.charAt(left) == s.charAt(right)) {
                    // s[left..right] is a palindrome, so it can be the last piece.
                    int cost = 0;
                    if (left > 0) {
                        int before = cuts[left - 1];  // already final
                        cost = before + 1;
                    }
                    cuts[right] = Math.min(cuts[right], cost);
                    left--;
                    right++;
                }
            }
        }
        return cuts[n - 1];
    }
}
