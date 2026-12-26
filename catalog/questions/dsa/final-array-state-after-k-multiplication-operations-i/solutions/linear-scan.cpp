#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getFinalState(vector<int>& nums, int k, int multiplier) {
        vector<int> res = nums;
        for (int op = 0; op < k; op++) {
            int min_idx = 0;
            for (int i = 1; i < (int)res.size(); i++) {
                if (res[i] < res[min_idx]) {  // strictly smaller, so a tie keeps the earlier index
                    min_idx = i;
                }
            }
            res[min_idx] *= multiplier;
        }
        return res;
    }
};
