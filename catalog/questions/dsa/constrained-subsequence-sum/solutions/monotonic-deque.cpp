#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int constrainedSubsetSum(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> bestEnding(n, 0);
        // Positions whose best sums decrease from front to back; the front is the best pick still in reach.
        deque<int> window;
        long long answer = nums[0];
        for (int i = 0; i < n; i++) {
            while (!window.empty() && window.front() < i - k) {
                window.pop_front();
            }
            // Carrying a negative sum never helps, so the carry is at least zero.
            long long carried = window.empty() ? 0 : max(0LL, bestEnding[window.front()]);
            bestEnding[i] = nums[i] + carried;
            answer = max(answer, bestEnding[i]);
            while (!window.empty() && bestEnding[window.back()] <= bestEnding[i]) {
                window.pop_back();
            }
            window.push_back(i);
        }
        return (int)answer;
    }
};
