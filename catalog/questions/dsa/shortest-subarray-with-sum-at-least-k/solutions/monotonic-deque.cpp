#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestSubarray(vector<int>& nums, int k) {
        int n = nums.size();
        // Running totals. They can pass 32-bit limits, so use 64 bits.
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        int best = n + 1;
        // Indexes into prefix, with increasing prefix values from front to back.
        deque<int> candidates;
        for (int j = 0; j <= n; j++) {
            while (!candidates.empty() && prefix[j] - prefix[candidates.front()] >= k) {
                best = min(best, j - candidates.front());
                candidates.pop_front();
            }
            while (!candidates.empty() && prefix[candidates.back()] >= prefix[j]) {
                candidates.pop_back();
            }
            candidates.push_back(j);
        }
        return best <= n ? best : -1;
    }
};
