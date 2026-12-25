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
                int frontValue = nums[i];
                int back = n - 1 - (t - i); // t - i values are gone from the back.
                int backValue = nums[back];
                long long afterFront = best[i] + mult * frontValue;
                nxt[i + 1] = max(nxt[i + 1], afterFront);
                long long afterBack = best[i] + mult * backValue;
                // The front way into nxt[i], if there is one, was written by the pass before.
                long long kept = max(nxt[i], afterBack);
                nxt[i] = kept;
            }
            best = nxt;
        }
        long long top = *max_element(best.begin(), best.end());
        return (int)top;
    }
};
