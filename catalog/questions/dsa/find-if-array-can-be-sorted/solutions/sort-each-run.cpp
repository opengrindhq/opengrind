#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSortArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> result;
        int i = 0;
        while (i < n) {
            int bits = __builtin_popcount(nums[i]);
            int j = i;
            vector<int> run;
            while (j < n && __builtin_popcount(nums[j]) == bits) {
                run.push_back(nums[j]);
                j++;
            }
            sort(run.begin(), run.end());
            result.insert(result.end(), run.begin(), run.end());
            i = j;
        }
        for (int k = 0; k + 1 < n; k++) {
            if (result[k] > result[k + 1]) return false;
        }
        return true;
    }
};
