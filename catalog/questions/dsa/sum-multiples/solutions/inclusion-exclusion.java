class Solution {
    public int sumOfMultiples(int n) {
        int singles = part(n, 3) + part(n, 5) + part(n, 7);
        int pairs = part(n, 15) + part(n, 21) + part(n, 35);  // numbers that two of the divisors share
        int triple = part(n, 105);  // numbers that all three share
        return singles - pairs + triple;
    }

    // The multiples of k up to n are k, 2k, ... mk, where m is n / k. Their sum is k * (1 + ... + m).
    private int part(int n, int k) {
        int m = n / k;
        return k * m * (m + 1) / 2;
    }
}
