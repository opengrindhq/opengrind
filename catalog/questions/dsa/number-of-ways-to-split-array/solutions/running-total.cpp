#include <vector>
using namespace std;

class Solution {
public:
    int waysToSplitArray(vector<int>& nums) {
        // Sums can reach about 10 billion, so they need a 64-bit type.
        long long total = 0;
        for (int x : nums) total += x;
        long long prefix = 0;
        int count = 0;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            prefix += nums[i];
            if (2 * prefix >= total) count++;
        }
        return count;
    }
};
