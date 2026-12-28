class Solution {
    public int[] coprimePrimeSums(int n) {
        int[] s = new int[n + 1];
        for (int m = 1; m <= n; m++) {
            int rest = m;
            for (int p = 2; p <= m; p++) {
                if (rest % p != 0) continue;
                while (rest % p == 0) rest /= p;
                int x = m / p;
                int last = x + 1;
                int c = 0;
                for (int k = 1; k <= last; k++) {
                    if (gcd(k, x) == 1) c++;
                }
                s[m] += c;
            }
        }
        return Arrays.copyOfRange(s, 1, n + 1);
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int remainder = a % b;
            a = b;
            b = remainder;
        }
        return a;
    }
}
