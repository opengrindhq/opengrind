class Solution {
    public int kthDigit(int n, int m, int k) {
        long power = 1;
        for (int i = 0; i < m; i++) power *= n;
        long unit = 1;
        for (int i = 1; i < k; i++) unit *= 10;
        long kept = power / unit;
        long digit = kept % 10;
        return (int) digit;
    }
}
