class Solution {
    public int numberOfArrays(String s, int k) {
        long mod = 1000000007L;
        int n = s.length();
        // A number with more digits than k is bigger than k, so no piece is longer than this.
        int longest = String.valueOf(k).length();
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int end = 1; end <= n; end++) {
            for (int length = 1; length <= Math.min(longest, end); length++) {
                int start = end - length;
                if (s.charAt(start) == '0') continue;
                long value = Long.parseLong(s.substring(start, end));
                if (value > k) continue;
                ways[end] = (ways[end] + ways[start]) % mod;
            }
        }
        return (int) ways[n];
    }
}
