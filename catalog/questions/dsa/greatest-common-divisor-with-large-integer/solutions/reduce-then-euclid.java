class Solution {
    public int[] gcdQueries(int[] a, String[] b) {
        int[] answers = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            long x = a[i];
            long r = 0;
            for (char ch : b[i].toCharArray()) {
                r = (r * 10 + (ch - '0')) % x;
            }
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
