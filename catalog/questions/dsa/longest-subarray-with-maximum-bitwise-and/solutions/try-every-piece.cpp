#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarray(vector<int>& nums) {
        int bestAnd = 0, bestLen = 0;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            int acc = -1;  // all bits set, so the first AND keeps the first number
            for (int j = i; j < n; j++) {
                acc &= nums[j];
                if (acc > bestAnd) {
                    bestAnd = acc;
                    bestLen = j - i + 1;
                } else if (acc == bestAnd) {
                    bestLen = max(bestLen, j - i + 1);
                }
            }
        }
        return bestLen;
    }
};
