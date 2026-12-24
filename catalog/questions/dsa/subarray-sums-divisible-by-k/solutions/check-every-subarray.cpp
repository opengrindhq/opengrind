#include <vector>
using namespace std;

class Solution {
public:
    int subarraysDivByK(vector<int>& nums, int k) {
        int n = nums.size(), count = 0;
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the sum of the piece from start to end
                int remainder = total % k;
                if (remainder == 0) count++;
            }
        }
        return count;
    }
};
