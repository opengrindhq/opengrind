#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestOnes(vector<int>& nums, int k) {
        int best = 0, left = 0, zeros = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            int value = nums[right];
            if (value == 0) zeros++;
            while (zeros > k) {
                if (nums[left] == 0) zeros--;
                left++;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
