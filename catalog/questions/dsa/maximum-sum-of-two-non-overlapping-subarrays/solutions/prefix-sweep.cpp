#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumTwoNoOverlap(vector<int>& nums, int firstLen, int secondLen) {
        int n = nums.size();
        vector<int> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int orders[2][2] = {{firstLen, secondLen}, {secondLen, firstLen}};
        int best = INT_MIN;
        for (int k = 0; k < 2; k++) {
            int a = orders[k][0], b = orders[k][1];
            int bestA = INT_MIN;
            for (int s = a; s <= n - b; s++) {
                bestA = max(bestA, prefix[s] - prefix[s - a]);
                best = max(best, bestA + prefix[s + b] - prefix[s]);
            }
        }
        return best;
    }
};
