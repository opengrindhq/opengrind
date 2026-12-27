#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int stoneGameVii(vector<int>& stones) {
        int n = stones.size();
        // prefix[i] is the total of the first i stones.
        vector<long long> prefix(n + 1, 0);
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + stones[k];
        // gap[i] is the best gap on the stretch that starts at i, for the length filled last. One stone alone gives 0.
        vector<long long> gap(n, 0);
        for (int length = 2; length <= n; length++) {
            vector<long long> filled(n - length + 1, 0);
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                // A turn scores what is left of the stretch. Then the other player moves first on that.
                long long scoreLeft = prefix[j + 1] - prefix[i + 1];
                long long scoreRight = prefix[j] - prefix[i];
                long long afterLeft = gap[i + 1];
                long long afterRight = gap[i];
                long long takeLeft = scoreLeft - afterLeft;
                long long takeRight = scoreRight - afterRight;
                filled[i] = max(takeLeft, takeRight);
            }
            gap = filled;
        }
        return (int)gap[0];
    }
};
