#include <vector>
using namespace std;

class Solution {
public:
    int firstMissingPositive(vector<int>& nums) {
        int n = nums.size();
        // One of 1 to n + 1 is always missing, so this loop always returns.
        for (int answer = 1; ; answer++) {
            int at = 0;
            while (at < n && nums[at] != answer) {
                at++;
            }
            if (at == n) {
                return answer;
            }
        }
    }
};
