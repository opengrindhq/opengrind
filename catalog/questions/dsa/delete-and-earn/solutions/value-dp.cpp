#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int deleteAndEarn(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        vector<int> points(top + 1, 0);
        for (int x : nums) points[x] += x;
        // The best totals from the values up to two back, and up to one back.
        int twoBack = 0, oneBack = 0;
        for (int v = 1; v <= top; v++) {
            int take = twoBack + points[v];  // taking v rules out v - 1
            int skip = oneBack;
            twoBack = oneBack;
            oneBack = max(take, skip);
        }
        return oneBack;
    }
};
