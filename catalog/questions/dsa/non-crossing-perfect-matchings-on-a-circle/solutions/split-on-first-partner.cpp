#include <vector>
using namespace std;

class Solution {
public:
    int countNonCrossingMatchings(int n) {
        const long long MOD = 1000000007LL;
        int m = n / 2;
        vector<long long> ways(m + 1, 0);
        ways[0] = 1; // no points: one way, tie nothing
        for (int pairs = 1; pairs <= m; pairs++) {
            long long total = 0;
            for (int k = 0; k < pairs; k++) {
                int inside = k;  // ropes between point 0 and its partner, 2k + 1
                int outside = pairs - 1 - k;  // ropes on the other side
                long long product = ways[inside] * ways[outside];
                total = (total + product) % MOD;
            }
            ways[pairs] = total;
        }
        return (int)ways[m];
    }
};
