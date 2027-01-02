#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSquaredIndexSum(vector<int>& x) {
        int n = x.size();
        vector<int> picks(n);  // which value each position takes
        iota(picks.begin(), picks.end(), 0);
        long long best = 0;
        do {
            long long total = 0;
            for (int i = 0; i < n; i++) {
                long long gap = x[picks[i]] - i;
                total += gap * gap;
            }
            best = max(best, total);
        } while (next_permutation(picks.begin(), picks.end()));
        return best;
    }
};
