class Solution {
    public String subStrHash(String s, int power, int modulo, int k, int hashValue) {
        long p = power, m = modulo;
        int n = s.length();
        // Weight of the last letter of a window: it is the one that leaves when the window slides left.
        long top = 1;
        for (int t = 0; t < k - 1; t++) top = top * p % m;
        int start = n - k;
        // Hash of the last window, built from its last letter back to its first.
        long h = 0;
        for (int t = k - 1; t >= 0; t--) h = (h * p + value(s, start + t)) % m;
        String answer = "";
        for (int i = start; i >= 0; i--) {
            if (h == hashValue) answer = s.substring(i, i + k);
            if (i > 0) {
                long drop = (h - value(s, i + k - 1) * top % m + m) % m;
                h = (value(s, i - 1) + p * drop) % m;
            }
        }
        return answer;
    }

    private static long value(String s, int i) {
        return s.charAt(i) - 'a' + 1;
    }
}
