#include <vector>
using namespace std;

class Solution {
public:
    int countArrangement(int n) {
        // ways[mask]: how many ways to fill the first positions with exactly the numbers in mask.
        // Bit v - 1 of mask is set when number v is already placed.
        vector<long long> ways(1 << n, 0);
        ways[0] = 1;
        for (int mask = 0; mask < (1 << n); mask++) {
            if (ways[mask] == 0) continue;
            int pos = __builtin_popcount(mask) + 1;  // the next position to fill
            if (pos > n) continue;
            for (int v = 1; v <= n; v++) {
                int bit = 1 << (v - 1);
                if ((mask & bit) == 0 && (v % pos == 0 || pos % v == 0)) {
                    ways[mask | bit] += ways[mask];
                }
            }
        }
        return (int)ways[(1 << n) - 1];
    }
};
