#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long findScore(vector<int>& nums) {
        int n = nums.size();
        vector<bool> marked(n, false);
        long long score = 0;
        while (find(marked.begin(), marked.end(), false) != marked.end()) {
            int best = -1;
            for (int i = 0; i < n; i++) {
                if (!marked[i] && (best == -1 || nums[i] < nums[best])) {
                    best = i;
                }
            }
            score += nums[best];
            for (int j = max(0, best - 1); j <= min(n - 1, best + 1); j++) {
                marked[j] = true;
            }
        }
        return score;
    }
};
