#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxOnes(vector<int>& nums) {
        int n = nums.size(), best = 0;
        for (int start = 0; start < n; start++) {
            int zeros = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] == 0) {
                    zeros++;
                    if (zeros > 1) break;
                }
                int length = end - start + 1;
                best = max(best, length);
            }
        }
        return best;
    }
};
