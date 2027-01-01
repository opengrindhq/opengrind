#include <vector>
using namespace std;

class Solution {
public:
    long long beautifulSubarrays(vector<int>& nums) {
        long long count = 0;
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            int running = 0;
            for (int end = start; end < n; end++) {
                running ^= nums[end];  // the XOR of the run from start to end
                if (running == 0) count++;
            }
        }
        return count;
    }
};
