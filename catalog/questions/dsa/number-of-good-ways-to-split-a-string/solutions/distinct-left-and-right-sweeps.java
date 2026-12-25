class Solution {
    public int numSplits(String s) {
        int n = s.length();
        // right[j] is the number of different letters in s[j..n-1]. seen and left are sets kept as bit masks, one bit a letter.
        int[] right = new int[n + 1];
        int seen = 0;
        for (int j = n - 1; j >= 0; j--) {
            seen |= 1 << (s.charAt(j) - 'a');
            right[j] = Integer.bitCount(seen);
        }
        int left = 0, good = 0;
        for (int i = 0; i + 1 < n; i++) {
            left |= 1 << (s.charAt(i) - 'a');
            // The cut after position i leaves s[0..i] on the left and s[i+1..n-1] on the right.
            int leftCount = Integer.bitCount(left);
            int rightCount = right[i + 1];
            if (leftCount == rightCount) good++;
        }
        return good;
    }
}
