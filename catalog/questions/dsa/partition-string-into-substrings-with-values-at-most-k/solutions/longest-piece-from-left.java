class Solution {
    public int minimumPartition(String s, int k) {
        int n = s.length(), pieces = 0, i = 0;
        while (i < n) {
            long value = 0;
            int j = i;
            // Grow the piece while its value stays at most k. One more digit always makes it bigger.
            while (j < n) {
                int digit = s.charAt(j) - '0';
                long longer = value * 10 + digit;
                if (longer > k) break;
                value = longer;
                j++;
            }
            if (j == i) return -1;  // this digit alone is above k
            pieces++;
            i = j;
        }
        return pieces;
    }
}
