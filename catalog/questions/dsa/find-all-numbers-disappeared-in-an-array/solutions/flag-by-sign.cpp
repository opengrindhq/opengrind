#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDisappearedNumbers(vector<int>& nums) {
        int n = nums.size();
        for (int k = 0; k < n; k++) {
            int x = abs(nums[k]);
            int i = x - 1;
            if (nums[i] > 0) nums[i] = -nums[i];
        }
        vector<int> missing;
        for (int v = 1; v <= n; v++) {
            if (nums[v - 1] > 0) missing.push_back(v);
        }
        return missing;
    }
};
