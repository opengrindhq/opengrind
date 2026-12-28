class Solution {
public:
    int modPow(int x, int n, int m) {
        long long result = 1 % m;
        for (int used = 0; used < n; used++) {
            long long product = result * x;
            result = product % m;
        }
        return (int)result;
    }
};
