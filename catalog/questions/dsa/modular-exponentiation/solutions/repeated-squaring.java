class Solution {
    public int modPow(int x, int n, int m) {
        long result = 1 % m;
        long base = x % m;
        while (n > 0) {
            if ((n & 1) == 1) {
                long product = result * base;
                result = product % m;
            }
            long square = base * base;
            base = square % m;
            n >>= 1;
        }
        return (int) result;
    }
}
