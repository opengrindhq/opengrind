#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortRotated(vector<int>& nums) {
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            vector<int> out(nums.begin() + start, nums.end());
            out.insert(out.end(), nums.begin(), nums.begin() + start);
            int drop = 0;
            for (int i = 1; i < n; i++) {
                int before = out[i - 1];
                int value = out[i];
                if (value < before) {
                    drop = i;
                    break;
                }
            }
            if (drop == 0) {
                return out;
            }
        }
        return nums;
    }
};
