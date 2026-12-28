#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAfterRangeIncrements(int n, vector<vector<int>>& operations) {
        vector<int> diff(n + 2, 0);
        for (auto& op : operations) {
            int l = op[0], past = op[1] + 1;
            diff[l] += 1;
            diff[past] -= 1;
        }
        int best = 0, total = 0;
        for (int i = 1; i <= n; i++) {
            total += diff[i];
            best = max(best, total);
        }
        return best;
    }
};
