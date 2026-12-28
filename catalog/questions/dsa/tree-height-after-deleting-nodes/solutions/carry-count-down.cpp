#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int heightAfterDeletions(vector<int>& parent, vector<int>& deleted) {
        int n = parent.size();
        vector<bool> gone(n, false);
        for (int d : deleted) gone[d] = true;
        vector<vector<int>> children(n);
        for (int i = 1; i < n; i++) children[parent[i]].push_back(i);
        int best = 0;
        vector<pair<int, int>> stack = {{0, 1}};
        while (!stack.empty()) {
            auto [v, count] = stack.back();
            stack.pop_back();
            best = max(best, count);
            for (int c : children[v]) {
                int passed = gone[c] ? count : count + 1;
                stack.push_back({c, passed});
            }
        }
        return best;
    }
};
