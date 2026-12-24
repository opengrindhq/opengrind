#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxResult(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> best = {nums[0]};  // best[i]: the largest score of a walk that lands on i
        for (int i = 1; i < n; i++) {
            int start = max(0, i - k);  // the furthest position that can jump to i
            int source = start;  // the position to jump from: the best score in reach
            for (int j = start; j < i; j++) {
                if (best[j] > best[source]) source = j;
            }
            best.push_back(nums[i] + best[source]);
        }
        return best[n - 1];
    }
};
