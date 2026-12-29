class Solution {
    public int longestPalindromeLength(String s) {
        int best = 0;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            int[] parity = new int[10]; // 1 for each digit whose count in the substring is odd
            int odd = 0; // how many digits have an odd count
            for (int end = start; end < n; end++) {
                int d = s.charAt(end) - '0';
                parity[d] ^= 1;
                odd += parity[d] == 1 ? 1 : -1;
                int length = end - start + 1;
                if (odd <= 1) best = Math.max(best, length);
            }
        }
        return best;
    }
}
