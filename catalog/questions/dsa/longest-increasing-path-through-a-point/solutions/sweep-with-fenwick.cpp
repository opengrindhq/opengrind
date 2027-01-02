#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPathLength(vector<vector<int>>& coordinates, int k) {
        int n = coordinates.size();
        vector<int> ys;
        for (int i = 0; i < n; i++) ys.push_back(coordinates[i][1]);
        sort(ys.begin(), ys.end());
        ys.erase(unique(ys.begin(), ys.end()), ys.end());
        int m = ys.size();
        vector<int> rank(n);
        for (int i = 0; i < n; i++) {
            rank[i] = lower_bound(ys.begin(), ys.end(), coordinates[i][1]) - ys.begin() + 1;
        }
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return coordinates[a][0] < coordinates[b][0]; });
        vector<int> before = longestEnding(coordinates, order, rank, m);
        vector<int> mirror(n);
        for (int i = 0; i < n; i++) mirror[i] = m + 1 - rank[i];
        vector<int> reversed(order.rbegin(), order.rend());
        vector<int> after = longestEnding(coordinates, reversed, mirror, m);
        return before[k] + after[k] - 1;
    }

private:
    static vector<int> longestEnding(const vector<vector<int>>& coordinates, const vector<int>& sweep,
                                     const vector<int>& keyRank, int m) {
        int n = sweep.size();
        vector<int> tree(m + 1, 0), best(n, 0);
        int start = 0;
        while (start < n) {
            int end = start;
            int x = coordinates[sweep[start]][0];
            while (end < n && coordinates[sweep[end]][0] == x) end++;
            for (int t = start; t < end; t++) {
                int p = sweep[t];
                int r = keyRank[p];
                int longest = 0;  // among the stored points with a smaller rank
                for (int i = r - 1; i > 0; i -= i & -i) longest = max(longest, tree[i]);
                best[p] = longest + 1;
            }
            for (int t = start; t < end; t++) {
                int p = sweep[t];
                for (int i = keyRank[p]; i <= m; i += i & -i) tree[i] = max(tree[i], best[p]);
            }
            start = end;
        }
        return best;
    }
};
