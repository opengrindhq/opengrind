#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int candlesHeight(int n, int k, vector<vector<int>>& queries) {
        vector<int> diff(n + 2, 0);
        for (auto& q : queries) {
            int left = q[0], past = q[1] + 1;
            diff[left]++;
            diff[past]--;
        }
        int above = k + 1;
        vector<int> heights(n + 1, 0);
        // atK[i] and atK1[i] count candles 1..i whose height is k or k+1.
        vector<int> atK(n + 1, 0), atK1(n + 1, 0);
        int height = 0;
        for (int i = 1; i <= n; i++) {
            height += diff[i];
            heights[i] = height;
            atK[i] = atK[i - 1] + (height == k);
            atK1[i] = atK1[i - 1] + (height == above);
        }
        int total = atK[n];
        int best = 0;
        for (auto& q : queries) {
            int left = q[0], right = q[1];
            int insideK = atK[right] - atK[left - 1];
            int insideK1 = atK1[right] - atK1[left - 1];
            int count = total - insideK + insideK1;
            best = max(best, count);
        }
        return best;
    }
};
