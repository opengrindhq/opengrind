#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumIncreasingTripletValue(vector<long long>& nums) {
        int n = nums.size();
        const long long NEG = LLONG_MIN;
        vector<long long> values(nums);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int m = values.size();
        // Fenwick tree over value ranks; a prefix query gives the largest earlier value below nums[j].
        vector<long long> tree(m + 1, NEG);
        vector<long long> suffix(n + 1, NEG);
        for (int k = n - 1; k >= 0; k--) suffix[k] = max(suffix[k + 1], nums[k]);
        long long best = NEG;
        for (int j = 0; j < n; j++) {
            int r = lower_bound(values.begin(), values.end(), nums[j]) - values.begin() + 1;
            long long left = NEG;
            for (int p = r - 1; p > 0; p -= p & -p) left = max(left, tree[p]);
            long long right = suffix[j + 1];
            if (left != NEG && right > nums[j]) best = max(best, left - nums[j] + right);
            for (int p = r; p <= m; p += p & -p) tree[p] = max(tree[p], nums[j]);
        }
        return best;
    }
};
