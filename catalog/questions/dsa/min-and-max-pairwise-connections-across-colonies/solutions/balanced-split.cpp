#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minMaxConnections(int m, int n) {
        // Fewest: r colonies hold q + 1 houses, the other n - r hold q.
        long long q = m / n, r = m % n;
        long long lo = r * ((q + 1) * q / 2) + (n - r) * (q * (q - 1) / 2);
        // Most: n - 1 colonies hold one house, and one colony holds the rest.
        long long big = m - n + 1;
        long long hi = big * (big - 1) / 2;
        return {lo, hi};
    }
};
