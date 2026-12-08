#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countQuadruplets(vector<int>& nums) {
        map<int, int> pairSums;
        int total = 0;
        int n = nums.size();
        for (int c = 0; c < n; c++) {
            if (c >= 2) {
                int b = c - 1;
                for (int a = 0; a < b; a++) pairSums[nums[a] + nums[b]]++;
            }
            for (int d = c + 1; d < n; d++) {
                auto found = pairSums.find(nums[d] - nums[c]);
                if (found != pairSums.end()) total += found->second;
            }
        }
        return total;
    }
};
