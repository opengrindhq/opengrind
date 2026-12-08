#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAfterRangeIncrements(int n, vector<vector<int>>& operations) {
        vector<int> diff(n + 2, 0);
        for (auto& op : operations) {
            diff[op[0]] += 1;
            diff[op[1] + 1] -= 1;
        }
        int best = 0, cur = 0;
        for (int i = 1; i <= n; i++) {
            cur += diff[i];
            best = max(best, cur);
        }
        return best;
    }
};
