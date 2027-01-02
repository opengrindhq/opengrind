class Solution {
public:
    int sumOrProduct(int n, int q) {
        if (q == 1) {
            return n * (n + 1) / 2;
        }
        long long product = 1;
        for (int k = 2; k <= n; k++) {
            long long full = product * k;
            product = full % 1000000007LL;
        }
        return (int)product;
    }
};
