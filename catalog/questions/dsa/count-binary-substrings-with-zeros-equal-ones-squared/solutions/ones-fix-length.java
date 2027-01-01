class Solution {
    public int countZeroSquareSubstrings(String s) {
        int n = s.length();
        int[] prefix = new int[n + 1];
        int seen = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '1') seen++;
            prefix[i + 1] = seen;
        }
        int total = 0;
        for (int k = 1; k <= n; k++) {
            int zeros = k * k;
            int length = k + zeros;
            if (length > n) break;
            for (int start = 0; start + length <= n; start++) {
                int end = start + length;
                int ones = prefix[end] - prefix[start];
                if (ones == k) total++;
            }
        }
        return total;
    }
}
