class Solution {
    public int numSplits(String s) {
        int n = s.length();
        // right[i] is the number of different letters in s[i:], kept as a bit mask of the letters seen.
        int[] right = new int[n + 1];
        int seen = 0;
        for (int i = n - 1; i >= 0; i--) {
            seen |= 1 << (s.charAt(i) - 'a');
            right[i] = Integer.bitCount(seen);
        }
        int left = 0, good = 0;
        for (int i = 0; i + 1 < n; i++) {
            left |= 1 << (s.charAt(i) - 'a');
            if (Integer.bitCount(left) == right[i + 1]) good++;
        }
        return good;
    }
}
