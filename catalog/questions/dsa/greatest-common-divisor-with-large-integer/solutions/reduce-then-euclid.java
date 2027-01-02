class Solution {
    public int[] gcdQueries(int[] a, String[] b) {
        int[] answers = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            long x = a[i];
            long r = 0;
            for (int k = 0; k < b[i].length(); k++) {
                long value = r * 10 + (b[i].charAt(k) - '0');
                r = value % x;
            }
            // gcd(x, b) equals gcd(x, r), so Euclid runs on x and r.
            long p = x, q = r;
            while (q != 0) {
                long t = p % q;
                p = q;
                q = t;
            }
            answers[i] = (int) p;
        }
        return answers;
    }
}
