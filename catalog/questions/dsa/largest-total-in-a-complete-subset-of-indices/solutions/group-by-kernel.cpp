#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSum(vector<int>& nums) {
        int n = nums.size();
        // leftover[i] is the squarefree part of i: every square factor of i is divided out.
        vector<int> leftover(n + 1);
        for (int i = 0; i <= n; i++) leftover[i] = i;
        for (int d = 2; d * d <= n; d++) {
            int sq = d * d;
            for (int m = sq; m <= n; m += sq) {
                while (leftover[m] % sq == 0) leftover[m] /= sq;
            }
        }
        // Two positions multiply to a square exactly when their leftovers match.
        vector<long long> sums(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            int k = leftover[i];
            int value = nums[i - 1];
            long long total = sums[k] + value;
            sums[k] = total;
        }
        return *max_element(sums.begin(), sums.end());
    }
};
