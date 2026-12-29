#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumDifference(vector<int>& nums) {
        int n = nums.size() / 3;
        long long best = LLONG_MAX;
        // A cut k puts the first k values on its left and the rest on its right. Each side needs n values.
        for (int k = n; k <= 2 * n; k++) {
            vector<int> small(nums.begin(), nums.begin() + k);
            vector<int> large(nums.begin() + k, nums.end());
            sort(small.begin(), small.end());
            sort(large.rbegin(), large.rend());
            long long low = 0;
            long long high = 0;
            for (int i = 0; i < n; i++) {
                low += small[i];
                high += large[i];
            }
            long long gap = low - high;
            best = min(best, gap);
        }
        return best;
    }
};
