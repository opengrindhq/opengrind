#include <vector>
using namespace std;

class Solution {
public:
    long long countAlternatingSubarrays(vector<int>& nums) {
        long long total = 0;
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            int end = start;
            total++;
            while (end + 1 < n && nums[end + 1] != nums[end]) {
                end++;
                total++;
            }
        }
        return total;
    }
};
