#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestOnes(vector<int>& nums, int k) {
        int best = 0;
        for (int start = 0; start < (int)nums.size(); start++) {
            int zeros = 0;
            for (int end = start; end < (int)nums.size(); end++) {
                if (nums[end] == 0) {
                    zeros++;
                    if (zeros > k) break;
                }
                int length = end - start + 1;
                best = max(best, length);
            }
        }
        return best;
    }
};
