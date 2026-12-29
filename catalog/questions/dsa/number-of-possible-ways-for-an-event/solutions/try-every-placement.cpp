#include <set>
#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

class Solution {
public:
    int numberOfWays(int n, int x, int y) {
        long long total = 0;
        // placement[p] is the stage of performer p.
        vector<int> placement(n, 1);
        while (true) {
            int bands = set<int>(placement.begin(), placement.end()).size();
            long long events = 1;
            for (int band = 0; band < bands; band++) events = events * y % MOD;
            total = (total + events) % MOD;

            // Next placement: count up like the digits of a number.
            int p = n - 1;
            while (p >= 0 && placement[p] == x) placement[p--] = 1;
            if (p < 0) return (int)total;
            placement[p]++;
        }
    }
};
