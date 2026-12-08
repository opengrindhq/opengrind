#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int deleteAndEarn(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        vector<int> points(top + 1, 0);
        for (int x : nums) points[x] += x;
        int twoBack = 0, oneBack = 0;
        for (int v = 1; v <= top; v++) {
            int next = max(oneBack, twoBack + points[v]);
            twoBack = oneBack;
            oneBack = next;
        }
        return oneBack;
    }
};
