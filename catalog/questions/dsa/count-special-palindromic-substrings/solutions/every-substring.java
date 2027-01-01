class Solution {
    public int countSpecialPalindromes(String s) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start + 1 < n; start++) {
            for (int end = start + 1; end < n; end++) {
                // Every letter must match the first one, except a letter at the exact middle.
                int pos = start;
                while (pos <= end && (s.charAt(pos) == s.charAt(start) || pos - start == end - pos)) {
                    pos++;
                }
                if (pos > end) {
                    total++;
                }
            }
        }
        return total;
    }
}
