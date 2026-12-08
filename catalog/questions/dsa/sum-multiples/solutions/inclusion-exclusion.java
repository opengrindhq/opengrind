class Solution {
    public int sumOfMultiples(int n) {
        return part(n, 3) + part(n, 5) + part(n, 7) - part(n, 15) - part(n, 21) - part(n, 35) + part(n, 105);
    }

    // The multiples of k up to n are k, 2k, ... mk, where m is n / k. Their sum is k * (1 + ... + m).
    private int part(int n, int k) {
        int m = n / k;
        return k * m * (m + 1) / 2;
    }
}
