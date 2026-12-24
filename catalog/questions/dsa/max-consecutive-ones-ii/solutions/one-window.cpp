#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxOnes(vector<int>& nums) {
        int left = 0, zeros = 0, best = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            if (nums[right] == 0) zeros++;
            while (zeros > 1) {
                if (nums[left] == 0) zeros--;
                left++;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
