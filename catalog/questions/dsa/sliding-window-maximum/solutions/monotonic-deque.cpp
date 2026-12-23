#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxSlidingWindow(vector<int>& nums, int k) {
        deque<int> window; // positions still waiting, their values decreasing from front to back
        vector<int> result;
        for (int i = 0; i < (int)nums.size(); i++) {
            int start = max(0, i - k + 1); // the window is start..i
            // The front has left the window.
            if (!window.empty() && window.front() < start) window.pop_front();
            // The back is no larger than the new number, and it leaves sooner.
            while (!window.empty() && nums[window.back()] <= nums[i]) window.pop_back();
            window.push_back(i);
            if (i >= k - 1) {
                int largest = nums[window.front()];
                result.push_back(largest);
            }
        }
        return result;
    }
};
