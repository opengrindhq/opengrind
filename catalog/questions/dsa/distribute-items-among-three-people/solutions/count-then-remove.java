class Solution {
    public long countDistributions(int n) {
        if (n < 3) return 0;
        long total = (long) (n - 1) * (n - 2) / 2;
        long low = n / 3 + 1;
        long high = (n - 1) / 2;
        long ties = Math.max(0, high - low + 1);
        long allEqual = (n % 3 == 0) ? 1 : 0;
        return total - 3 * ties - allEqual;
    }
}
