class Solution {
    public int countPrimeSplits(String s) {
        int n = s.length();
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                String piece = s.substring(start, end);  // the last piece, if the cut before it is at start
                boolean prime = s.charAt(start) != '0' && isPrime(Long.parseLong(piece));
                if (prime) {
                    ways[end] += ways[start];
                }
            }
        }
        return (int) ways[n];
    }

    private boolean isPrime(long x) {
        if (x < 2) return false;
        if (x % 2 == 0) return x == 2;
        for (long d = 3; d * d <= x; d += 2) {
            if (x % d == 0) return false;
        }
        return true;
    }
}
