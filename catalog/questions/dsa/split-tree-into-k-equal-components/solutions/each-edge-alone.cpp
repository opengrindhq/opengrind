#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitEqual(vector<vector<int>>& adj, int k) {
        int n = adj.size();
        if (n % k != 0) return false;
        int need = n / k;
        int cuts = 0;
        for (int a = 0; a < n; a++) {
            for (int b : adj[a]) {
                if (a > b) continue;  // each edge once
                // Count the nodes on b's side of the edge, never stepping back over it.
                int count = 0;
                vector<pair<int, int>> todo = {{b, a}};
                while (!todo.empty()) {
                    auto [u, came] = todo.back();
                    todo.pop_back();
                    count++;
                    for (int v : adj[u]) {
                        if (v != came) todo.push_back({v, u});
                    }
                }
                int rest = count % need;
                if (rest == 0) cuts++;
            }
        }
        return cuts == k - 1;
    }
};
