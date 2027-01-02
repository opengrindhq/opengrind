#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minMismatches(vector<string>& codes, vector<vector<int>>& roads, string& target) {
        int n = codes.size();
        int k = target.size() / 3;
        vector<vector<int>> adj(n);
        for (auto& r : roads) {
            adj[r[0]].push_back(r[1]);
            adj[r[1]].push_back(r[0]);
        }
        const int INF = 1000000000;
        auto cost = [&](int city, int start) {
            int c = 0;
            for (int i = 0; i < 3; i++)
                if (codes[city][i] != target[start + i]) c++;
            return c;
        };
        // first[c]: letters city c gets wrong in the first block.
        vector<int> first(n);
        for (int c = 0; c < n; c++) first[c] = cost(c, 0);
        vector<int> best = first;
        for (int t = 1; t < k; t++) {
            vector<int> nxt(n, INF);
            for (int c = 0; c < n; c++) {
                // The smallest count among the cities the walk can come from.
                int reach = INF;
                for (int p : adj[c]) reach = min(reach, best[p]);
                if (reach < INF) {
                    int wrong = cost(c, 3 * t);
                    nxt[c] = reach + wrong;
                }
            }
            best = nxt;
        }
        return *min_element(best.begin(), best.end());
    }
};
