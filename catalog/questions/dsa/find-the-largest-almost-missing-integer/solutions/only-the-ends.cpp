#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int largestInteger(vector<int>& nums, int k) {
        int n = nums.size();
        if (k == n) return *max_element(nums.begin(), nums.end());  // one window holds everything
        unordered_map<int, int> copies;
        for (int value : nums) copies[value]++;
        // With k = 1 every position is in one window. Otherwise only the two ends are.
        vector<int> candidates = k == 1 ? nums : vector<int>{nums.front(), nums.back()};
        int best = -1;
        for (int x : candidates)
            if (copies[x] == 1 && x > best) best = x;
        return best;
    }
};
