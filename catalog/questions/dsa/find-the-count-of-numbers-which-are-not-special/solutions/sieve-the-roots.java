class Solution {
    public int nonSpecialCount(int l, int r) {
        int root = (int) Math.sqrt(r);
        while ((long) root * root > r) root--;
        while ((long) (root + 1) * (root + 1) <= r) root++;
        boolean[] isPrime = new boolean[root + 1];
        Arrays.fill(isPrime, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (int p = 2; (long) p * p <= root; p++) {
            if (isPrime[p]) {
                for (int m = p * p; m <= root; m += p) {
                    isPrime[m] = false;
                }
            }
        }
        int special = 0;
        for (int p = 2; p <= root; p++) {
            if (isPrime[p] && (long) p * p >= l) {
                special++;
            }
        }
        return (r - l + 1) - special;
    }
}
