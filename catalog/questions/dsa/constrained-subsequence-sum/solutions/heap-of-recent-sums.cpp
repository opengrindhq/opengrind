#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int constrainedSubsetSum(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> bestEnding;  // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
        priority_queue<pair<int, int>> heap;  // (best sum, position), the largest sum on top
        for (int i = 0; i < n; i++) {
            int start = max(0, i - k);  // the furthest earlier pick in reach
            while (!heap.empty() && heap.top().second < start) {
                heap.pop();  // it is out of reach for good
            }
            // A negative sum is never carried: starting fresh is better.
            int carried = heap.empty() ? 0 : max(0, heap.top().first);
            bestEnding.push_back(nums[i] + carried);
            heap.push({bestEnding[i], i});
        }
        return *max_element(bestEnding.begin(), bestEnding.end());
    }
};
