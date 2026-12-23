class Solution {
    public String longestPrefix(String s) {
        int n = s.length();
        for (int k = n - 1; k > 0; k--) {
            // Compare the prefix of length k with the suffix of length k, one letter at a time.
            int start = n - k;
            int same = 0;
            while (same < k && s.charAt(same) == s.charAt(start + same)) {
                same++;
            }
            if (same == k) {
                return s.substring(0, k);
            }
        }
        return "";
    }
}
