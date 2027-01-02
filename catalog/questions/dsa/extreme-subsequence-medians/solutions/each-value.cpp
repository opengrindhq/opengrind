#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> extremeMedians(vector<int>& nums, int k) {
        vector<int> s(nums);
        sort(s.begin(), s.end());
        int n = s.size();
        int below = (k - 1) / 2;  // how many chosen values come before the median
        int above = k - 1 - below;  // how many come after it
        vector<int> possible;  // the values that can be a median, smallest first
        for (int p = 0; p < n; p++) {
            int before = p;
            int after = n - 1 - p;
            if (before >= below && after >= above) possible.push_back(s[p]);
        }
        return {possible.back(), possible.front()};
    }
};
