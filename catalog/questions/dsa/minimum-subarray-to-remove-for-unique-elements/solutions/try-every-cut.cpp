#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    bool repeats(const vector<int>& nums, int p, int j) {
        unordered_set<int> kept(nums.begin(), nums.begin() + p);
        kept.insert(nums.begin() + j, nums.end());
        return (int)kept.size() < p + (int)nums.size() - j;
    }

public:
    int minRemoval(vector<int>& nums) {
        int n = nums.size();
        int best = n;
        for (int p = 0; p <= n; p++) {  // the front that stays is the first p values
            int j = p;  // the back that stays starts at j
            // Move j right until the values that stay are all different.
            while (j <= n && repeats(nums, p, j)) j++;
            if (j <= n) {
                int removed = j - p;
                best = min(best, removed);
            }
        }
        return best;
    }
};
