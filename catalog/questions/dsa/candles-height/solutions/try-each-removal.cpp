#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int candlesHeight(int n, int k, vector<vector<int>>& queries) {
        vector<int> heights(n + 1, 0);
        for (auto& q : queries) {
            for (int i = q[0]; i <= q[1]; i++) heights[i]++;
        }
        int best = 0;
        for (auto& q : queries) {
            vector<int> after = heights;
            for (int i = q[0]; i <= q[1]; i++) after[i]--;
            int count = 0;
            for (int i = 1; i <= n; i++) {
                if (after[i] == k) count++;
            }
            best = max(best, count);
        }
        return best;
    }
};
