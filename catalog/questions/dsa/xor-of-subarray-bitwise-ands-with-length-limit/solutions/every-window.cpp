#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int subarrayAndXor(vector<int>& nums, int k) {
        int n = nums.size();
        int result = 0;
        for (int start = 0; start < n; start++) {
            int anded = -1;  // all 1s in binary, so the first & gives nums[start]
            for (int end = start; end < min(n, start + k); end++) {
                anded &= nums[end];
                result ^= anded;
            }
        }
        return result;
    }
};
