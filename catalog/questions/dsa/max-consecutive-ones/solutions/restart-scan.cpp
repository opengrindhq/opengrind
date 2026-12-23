#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxConsecutiveOnes(vector<int>& nums) {
        int n = (int)nums.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int end = start;
            while (end < n && nums[end] == 1) {
                end++;
            }
            int length = end - start;
            best = max(best, length);
        }
        return best;
    }
};
