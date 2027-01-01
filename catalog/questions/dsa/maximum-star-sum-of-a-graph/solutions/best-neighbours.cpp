#include <algorithm>
#include <climits>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxStarSum(vector<int>& vals, vector<vector<int>>& edges, int k) {
        int n = (int)vals.size();
        vector<vector<int>> around(n);  // the values of each node's neighbours
        for (auto& e : edges) {
            around[e[0]].push_back(vals[e[1]]);
            around[e[1]].push_back(vals[e[0]]);
        }
        long long best = LLONG_MIN;
        for (int c = 0; c < n; c++) {
            // Only positive neighbours can raise the sum, and a star takes the largest of them.
            vector<int> positive;
            for (int v : around[c]) if (v > 0) positive.push_back(v);
            sort(positive.begin(), positive.end(), greater<int>());
            int taken = min(k, (int)positive.size());  // how many the star takes
            long long total = vals[c];
            for (int i = 0; i < taken; i++) total += positive[i];
            best = max(best, total);
        }
        return (int)best;
    }
};
