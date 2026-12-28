#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(vector<int>& nums, int k, int dist) {
        int n = nums.size();
        int need = k - 1;
        long long best = LLONG_MAX;
        for (int left = 1; left < n - dist; left++) {
            int right = left + dist;
            // Any `need` positions from left to right are allowed starts, so take the cheapest.
            vector<int> window(nums.begin() + left, nums.begin() + right + 1);
            sort(window.begin(), window.end());
            long long cost = 0;
            for (int r = 0; r < need; r++) cost += window[r];
            best = min(best, cost);
        }
        long long total = nums[0] + best;
        return total;
    }
};
