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
        int smallest = s[below];
        int largest = s[n - 1 - above];
        return {largest, smallest};
    }
};
