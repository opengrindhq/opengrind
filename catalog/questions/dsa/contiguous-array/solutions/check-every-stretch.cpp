#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxLength(vector<int>& nums) {
        int best = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            int ones = 0, zeros = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] == 1) {
                    ones++;
                } else {
                    zeros++;
                }
                if (ones == zeros) {
                    int length = end - start + 1;
                    best = max(best, length);
                }
            }
        }
        return best;
    }
};
