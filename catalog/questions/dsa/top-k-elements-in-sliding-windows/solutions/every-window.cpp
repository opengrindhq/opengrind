#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> topInWindows(vector<int>& nums, int size, int top) {
        vector<vector<int>> result;
        for (int start = 0; start + size <= (int)nums.size(); start++) {
            int end = start + size - 1; // the window is start..end
            vector<int> window(nums.begin() + start, nums.begin() + end + 1);
            sort(window.begin(), window.end(), greater<int>());
            vector<int> largest(window.begin(), window.begin() + top);
            result.push_back(largest);
        }
        return result;
    }
};
