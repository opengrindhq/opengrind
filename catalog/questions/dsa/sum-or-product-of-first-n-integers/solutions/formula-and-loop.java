class Solution {
    public int sumOrProduct(int n, int q) {
        if (q == 1) {
            return n * (n + 1) / 2;
        }
        long product = 1;
        for (int k = 2; k <= n; k++) {
            product = product * k % 1000000007L;
        }
        return (int) product;
    }
}
