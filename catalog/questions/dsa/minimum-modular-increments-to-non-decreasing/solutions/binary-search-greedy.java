class Solution {
    public int minIncrements(int modulus, int[] values) {
        int lo = 0, hi = modulus - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (feasible(modulus, values, mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private boolean feasible(int modulus, int[] values, int k) {
        int prev = 0;
        for (int a : values) {
            if (((prev - a) % modulus + modulus) % modulus <= k) continue;
            if (a > prev) prev = a;
            else return false;
        }
        return true;
    }
}
