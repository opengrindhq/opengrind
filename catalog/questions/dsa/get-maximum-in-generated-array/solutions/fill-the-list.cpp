#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int getMaximumGenerated(int n) {
        if (n == 0) return 0;
        vector<int> values(n + 1, 0);
        values[1] = 1;
        int best = 1;
        for (int k = 2; k <= n; k++) {
            values[k] = (k % 2 == 0) ? values[k / 2] : values[k / 2] + values[k / 2 + 1];
            best = max(best, values[k]);
        }
        return best;
    }
};
