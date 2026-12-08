#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minMaxConnections(int m, int n) {
        long long q = m / n, r = m % n;
        long long lo = r * ((q + 1) * q / 2) + (n - r) * (q * (q - 1) / 2);
        long long big = m - n + 1;
        long long hi = big * (big - 1) / 2;
        return {lo, hi};
    }
};
