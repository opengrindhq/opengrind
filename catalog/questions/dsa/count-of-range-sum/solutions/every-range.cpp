#include <vector>
using namespace std;

class Solution {
public:
    int countRangeSum(vector<int>& nums, int lower, int upper) {
        vector<long long> prefix(nums.size() + 1, 0);
        for (size_t i = 0; i < nums.size(); i++) prefix[i + 1] = prefix[i] + nums[i];
        int count = 0;
        for (size_t i = 0; i < prefix.size(); i++) {
            for (size_t j = i + 1; j < prefix.size(); j++) {
                // The numbers from position i up to, but not including, position j.
                long long stretch = prefix[j] - prefix[i];
                bool fits = lower <= stretch && stretch <= upper;
                if (fits) count++;
            }
        }
        return count;
    }
};
