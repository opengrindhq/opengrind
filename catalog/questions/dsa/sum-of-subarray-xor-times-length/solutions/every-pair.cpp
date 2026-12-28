#include <vector>
using namespace std;

class Solution {
public:
    long long xorLengthSum(vector<int>& nums) {
        long long total = 0;
        int n = nums.size();
        for (int left = 0; left < n; left++) {
            int running = 0;
            for (int right = left; right < n; right++) {
                running ^= nums[right];
                int length = right - left + 1;
                int added = running * length;
                total += added;
            }
        }
        return total;
    }
};
