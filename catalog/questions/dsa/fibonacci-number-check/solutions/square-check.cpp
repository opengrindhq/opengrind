#include <cmath>
using namespace std;

class Solution {
public:
    bool isFibonacci(int n) {
        return isSquare(5LL * n * n + 4) || isSquare(5LL * n * n - 4);
    }

private:
    bool isSquare(long long x) {
        if (x < 0) return false;
        long long r = (long long)sqrt((double)x);
        while (r * r > x) r--;
        while ((r + 1) * (r + 1) <= x) r++;
        return r * r == x;
    }
};
