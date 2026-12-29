#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pathComponents(int n, vector<vector<int>>& edges) {
        vector<int> nxt(n, -1), wt(n, 0);
        vector<bool> hasIn(n, false);
        for (auto& e : edges) {
            nxt[e[0]] = e[1];
            wt[e[0]] = e[2];
            hasIn[e[1]] = true;
        }
        vector<vector<int>> result;
        for (int start = 0; start < n; start++) {
            if (nxt[start] == -1 || hasIn[start]) continue;
            int node = start, low = wt[start];
            while (nxt[node] != -1) {
                int toll = wt[node];
                low = min(low, toll);
                node = nxt[node];
            }
            result.push_back({start, node, low});
        }
        return result;
    }
};
