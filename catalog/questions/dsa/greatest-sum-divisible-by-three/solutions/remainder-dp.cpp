#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumDivThree(vector<int>& nums) {
        const long long NEG = -1000000000000000000LL;
        // best[r]: the largest sum of a chosen set whose remainder mod 3 is r (NEG if there is none yet).
        long long best[3] = {0, NEG, NEG};
        for (int x : nums) {
            long long nxt[3] = {best[0], best[1], best[2]};
            for (int r = 0; r < 3; r++) {
                if (best[r] == NEG) continue;
                int t = (r + x) % 3;
                nxt[t] = max(nxt[t], best[r] + x);
            }
            for (int r = 0; r < 3; r++) best[r] = nxt[r];
        }
        return (int)best[0];
    }
};
