#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int heightAfterDeletions(vector<int>& parent, vector<int>& deleted) {
        int n = parent.size();
        vector<bool> gone(n, false);
        for (int v : deleted) gone[v] = true;
        vector<vector<int>> children(n);
        for (int v = 1; v < n; v++) children[parent[v]].push_back(v);
        int best = 0;
        vector<pair<int, int>> stack = {{0, 1}};
        while (!stack.empty()) {
            pair<int, int> top = stack.back();
            stack.pop_back();
            best = max(best, top.second);
            for (int c : children[top.first]) {
                stack.push_back({c, gone[c] ? top.second : top.second + 1});
            }
        }
        return best;
    }
};
