#include <vector>
using namespace std;

class Solution {
public:
    long long countAlternatingSubarrays(vector<int>& nums) {
        long long total = 0;
        long long run = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            if (i > 0 && nums[i] != nums[i - 1]) {
                run++;
            } else {
                run = 1;
            }
            total += run;
        }
        return total;
    }
};
