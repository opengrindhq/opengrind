#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

struct Star {
    int taken;  // how many neighbours it takes
    long long total;
};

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
            // Every star at c. The first takes no neighbours.
            vector<Star> stars = {{0, vals[c]}};
            for (int v : around[c]) {
                size_t size = stars.size();
                for (size_t i = 0; i < size; i++) {
                    Star star = stars[i];
                    if (star.taken < k) stars.push_back({star.taken + 1, star.total + v});
                }
            }
            for (const Star& star : stars) best = max(best, star.total);
        }
        return (int)best;
    }
};
