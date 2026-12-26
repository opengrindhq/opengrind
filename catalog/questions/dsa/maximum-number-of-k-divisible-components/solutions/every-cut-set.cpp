#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    int find(const vector<int>& group, int x) {
        while (group[x] != x) x = group[x];
        return x;
    }

public:
    int maxKDivisibleComponents(int n, vector<vector<int>>& edges, vector<int>& values, int k) {
        int m = edges.size();
        int best = 0;
        // Try every set of edges to cut. Bit i of `cut` says whether edge i is removed.
        // Far too slow long before the bits of a 64-bit number run out.
        long long last = 1LL << min(m, 62);
        for (long long cut = 0; cut < last; cut++) {
            // Join the two ends of every edge that stays.
            vector<int> group(n);
            for (int v = 0; v < n; v++) group[v] = v;
            for (int i = 0; i < m; i++) {
                bool removed = i < 62 && ((cut >> i) & 1);
                if (!removed) group[find(group, edges[i][0])] = find(group, edges[i][1]);
            }
            vector<long long> totals(n, 0);
            for (int v = 0; v < n; v++) totals[find(group, v)] += values[v];
            int pieces = 0;
            bool good = true;
            for (int v = 0; v < n; v++) {
                if (group[v] == v) {
                    pieces++;
                    if (totals[v] % k != 0) good = false;
                }
            }
            if (good) best = max(best, pieces);
        }
        return best;
    }
};
