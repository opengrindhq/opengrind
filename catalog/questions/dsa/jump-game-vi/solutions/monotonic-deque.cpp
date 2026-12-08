#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int maxResult(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> best(n);
        best[0] = nums[0];
        deque<int> candidates = {0};
        for (int i = 1; i < n; i++) {
            if (candidates.front() < i - k) candidates.pop_front();
            best[i] = nums[i] + best[candidates.front()];
            while (!candidates.empty() && best[candidates.back()] <= best[i]) candidates.pop_back();
            candidates.push_back(i);
        }
        return (int)best[n - 1];
    }
};
