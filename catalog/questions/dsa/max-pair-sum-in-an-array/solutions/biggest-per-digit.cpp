#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums) {
        vector<int> biggest(10, 0);  // biggest number seen so far for each largest digit; 0 means none yet
        int best = -1;
        for (int x : nums) {
            int digit = 0;
            for (int rest = x; rest > 0; rest /= 10) {
                digit = max(digit, rest % 10);
            }
            if (biggest[digit] > 0) {
                best = max(best, biggest[digit] + x);
            }
            biggest[digit] = max(biggest[digit], x);
        }
        return best;
    }
};
