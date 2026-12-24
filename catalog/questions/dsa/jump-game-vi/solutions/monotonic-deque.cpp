#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int maxResult(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> best = {nums[0]};  // best[i]: the largest score of a walk that lands on i
        deque<int> candidates = {0};  // positions still worth jumping from, their scores decreasing from front to back
        for (int i = 1; i < n; i++) {
            int start = max(0, i - k);  // the furthest position that can jump to i
            if (candidates.front() < start) {
                candidates.pop_front();  // it is out of reach for good
            }
            int source = candidates.front();  // the front holds the best score in reach
            int total = nums[i] + best[source];
            best.push_back(total);
            while (!candidates.empty() && best[candidates.back()] <= total) {
                candidates.pop_back();  // no larger than total, and it goes out of reach sooner
            }
            candidates.push_back(i);
        }
        return best[n - 1];
    }
};
