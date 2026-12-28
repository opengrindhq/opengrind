#include <vector>
using namespace std;

class Solution {
public:
    long long countGroups(vector<int>& nums) {
        int n = (int)nums.size();
        long long total = 0;
        for (int first = 0; first < n - 1; first++) {
            for (int second = first + 1; second < n; second++) {
                long long pairSum = (long long)nums[first] + nums[second];
                int found = pairSum % 3 == 0 ? 1 : 0;  // the pair on its own
                for (int third = second + 1; third < n; third++) {
                    if ((pairSum + nums[third]) % 3 == 0) found++;
                }
                total += found;
            }
        }
        return total;
    }
};
