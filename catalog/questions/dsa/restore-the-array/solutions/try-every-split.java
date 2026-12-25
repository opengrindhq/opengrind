class Solution {
    public int numberOfArrays(String s, int k) {
        long mod = 1000000007L;
        int n = s.length();
        long[] ways = new long[n + 1]; // ways[i]: how many lists print the first i digits
        ways[0] = 1;
        for (int end = 1; end <= n; end++) {
            long total = 0;
            for (int start = 0; start < end; start++) {
                if (s.charAt(start) == '0' || end - start > String.valueOf(k).length()) continue;
                long piece = Long.parseLong(s.substring(start, end)); // the last number of the list
                if (piece <= k) {
                    total = (total + ways[start]) % mod;
                }
            }
            ways[end] = total;
        }
        return (int) ways[n];
    }
}
