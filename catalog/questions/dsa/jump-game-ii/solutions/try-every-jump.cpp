#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int jump(vector<int>& nums) {
        int n = (int)nums.size();
        // n stands for "not reached yet": no real count of jumps is that large.
        vector<int> fewest(n, n);
        fewest[0] = 0;
        for (int j = 1; j < n; j++) {
            for (int i = 0; i < j; i++) {
                int far = i + nums[i];  // where the longest jump from cell i lands
                if (far >= j) {
                    int count = fewest[i] + 1;
                    fewest[j] = min(fewest[j], count);
                }
            }
        }
        return fewest[n - 1];
    }
};
