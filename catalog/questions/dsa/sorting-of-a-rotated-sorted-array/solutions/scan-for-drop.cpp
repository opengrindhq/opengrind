#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortRotated(vector<int>& nums) {
        int n = (int)nums.size();
        int start = 0;
        for (int i = 1; i < n; i++) {
            if (nums[i] < nums[i - 1]) {
                start = i;
                break;
            }
        }
        vector<int> out(nums.begin() + start, nums.end());
        out.insert(out.end(), nums.begin(), nums.begin() + start);
        return out;
    }
};
