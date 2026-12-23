#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxSlidingWindow(vector<int>& nums, int k) {
        priority_queue<pair<int, int>> heap; // (value, position), the largest value on top
        vector<int> result;
        for (int i = 0; i < (int)nums.size(); i++) {
            int start = max(0, i - k + 1); // the window is start..i
            heap.push({nums[i], i});
            if (i >= k - 1) {
                while (heap.top().second < start) heap.pop(); // it has left the window
                int top = heap.top().second;
                result.push_back(nums[top]);
            }
        }
        return result;
    }
};
