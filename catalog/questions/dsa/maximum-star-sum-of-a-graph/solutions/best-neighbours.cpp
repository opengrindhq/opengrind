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
            vector<int>& nb = around[c];
            sort(nb.begin(), nb.end(), greater<int>());
            // Only positive neighbours raise the sum, and the largest ones come first.
            long long total = vals[c];
            for (int i = 0; i < (int)nb.size() && i < k && nb[i] > 0; i++) total += nb[i];
            best = max(best, total);
        }
        return (int)best;
    }
};
