#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getConcatenation(vector<int>& nums) {
        int n = (int)nums.size();
        vector<int> ans(2 * n);
        for (int i = 0; i < n; i++) {
            int j = i + n;
            ans[i] = nums[i];
            ans[j] = nums[i];
        }
        return ans;
    }
};
