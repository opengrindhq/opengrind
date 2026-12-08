#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int candlesHeight(int n, int k, vector<vector<int>>& queries) {
        vector<int> diff(n + 2, 0);
        for (auto& q : queries) {
            diff[q[0]]++;
            diff[q[1] + 1]--;
        }
        vector<int> atK(n + 1, 0), atK1(n + 1, 0);
        int height = 0;
        for (int i = 1; i <= n; i++) {
            height += diff[i];
            atK[i] = atK[i - 1] + (height == k);
            atK1[i] = atK1[i - 1] + (height == k + 1);
        }
        int best = 0;
        for (auto& q : queries) {
            int insideK = atK[q[1]] - atK[q[0] - 1];
            int insideK1 = atK1[q[1]] - atK1[q[0] - 1];
            best = max(best, atK[n] - insideK + insideK1);
        }
        return best;
    }
};
