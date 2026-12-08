#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(vector<int>& nums, vector<int>& multipliers) {
        const long long NEG = -(1LL << 60);
        int n = nums.size();
        int m = multipliers.size();
        // best[i] is the top score so far when i of the turns took from the front.
        vector<long long> best(1, 0);
        for (int t = 0; t < m; t++) {
            vector<long long> nxt(t + 2, NEG);
            long long mult = multipliers[t];
            for (int i = 0; i <= t; i++) {
                nxt[i + 1] = max(nxt[i + 1], best[i] + mult * nums[i]);
                nxt[i] = max(nxt[i], best[i] + mult * nums[n - 1 - (t - i)]);
            }
            best = nxt;
        }
        return (int)*max_element(best.begin(), best.end());
    }
};
