#include <vector>
using namespace std;

class Solution {
public:
    long long countEvenProductSubarrays(vector<int>& nums) {
        long long count = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            bool hasEven = false;
            int found = 0;
            int allOdd = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] % 2 == 0) {
                    hasEven = true;
                }
                if (hasEven) {
                    found++;
                } else {
                    allOdd++;
                }
            }
            count += found;
        }
        return count;
    }
};
