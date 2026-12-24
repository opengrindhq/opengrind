#include <vector>

using namespace std;

class Solution {
public:
    long long zeroFilledSubarray(vector<int>& nums) {
        int n = nums.size();
        long long ans = 0;
        for (int i = 0; i < n; i++) {
            long long found = 0;
            for (int j = i; j < n; j++) {
                if (nums[j] != 0) {
                    break;
                }
                found++;
            }
            ans += found;
        }
        return ans;
    }
};
