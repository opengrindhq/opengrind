class Solution {
public:
    int modPow(int x, int n, int m) {
        long long result = 1 % m;
        long long base = x % m;
        while (n > 0) {
            if (n & 1) {
                long long product = result * base;
                result = product % m;
            }
            long long square = base * base;
            base = square % m;
            n >>= 1;
        }
        return (int)result;
    }
};
