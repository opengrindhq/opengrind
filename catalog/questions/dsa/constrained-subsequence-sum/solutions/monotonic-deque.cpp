#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int constrainedSubsetSum(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> bestEnding;  // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
        deque<int> window;  // positions still worth carrying from, their best sums decreasing from front to back
        for (int i = 0; i < n; i++) {
            int start = max(0, i - k);  // the furthest earlier pick in reach
            while (!window.empty() && window.front() < start) {
                window.pop_front();  // it is out of reach for good
            }
            // A negative sum is never carried: starting fresh is better.
            int carried = window.empty() ? 0 : max(0, bestEnding[window.front()]);
            int total = nums[i] + carried;
            bestEnding.push_back(total);
            while (!window.empty() && bestEnding[window.back()] <= total) {
                window.pop_back();  // no larger than total, and it goes out of reach sooner
            }
            window.push_back(i);
        }
        return *max_element(bestEnding.begin(), bestEnding.end());
    }
};
