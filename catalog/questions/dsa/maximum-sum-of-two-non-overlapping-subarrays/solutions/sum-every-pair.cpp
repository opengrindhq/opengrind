#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumTwoNoOverlap(vector<int>& nums, int firstLen, int secondLen) {
        int n = nums.size();
        int best = -1;
        // Every start of the first run against every start of the second run, summed directly.
        for (int a = 0; a <= n - firstLen; a++) {
            for (int b = 0; b <= n - secondLen; b++) {
                if (a + firstLen <= b || b + secondLen <= a) {
                    int total = 0;
                    for (int i = a; i < a + firstLen; i++) total += nums[i];
                    for (int i = b; i < b + secondLen; i++) total += nums[i];
                    best = max(best, total);
                }
            }
        }
        return best;
    }
};
