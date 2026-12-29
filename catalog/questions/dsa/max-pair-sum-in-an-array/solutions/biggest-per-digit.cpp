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
            int partner = biggest[digit];
            if (partner > 0) {
                int total = partner + x;
                best = max(best, total);
            }
            biggest[digit] = max(partner, x);
        }
        return best;
    }
};
