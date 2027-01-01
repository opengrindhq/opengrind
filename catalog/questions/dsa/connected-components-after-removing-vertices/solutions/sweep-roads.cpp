#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> componentsAfterRemoval(int n, vector<vector<int>>& edges, vector<int>& invaders) {
        vector<bool> gone(n, false);
        for (int v : invaders) gone[v] = true;
        vector<bool> grouped(n, false);
        vector<vector<int>> result;
        for (int start = 0; start < n; start++) {
            if (gone[start] || grouped[start]) continue;
            grouped[start] = true;
            vector<int> group{start};
            bool grew = true;
            while (grew) {
                grew = false;
                for (auto& e : edges) {
                    int u = e[0], v = e[1];
                    if (gone[u] || gone[v] || grouped[u] == grouped[v]) continue;
                    // One end is in the group and the other isn't: pull that one in.
                    int joined = grouped[u] ? v : u;
                    grouped[joined] = true;
                    group.push_back(joined);
                    grew = true;
                }
            }
            sort(group.begin(), group.end());
            result.push_back(group);
        }
        return result;
    }
};
