#include <algorithm>
#include <array>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPath(vector<int>& parent, string s) {
        int n = parent.size();
        vector<vector<int>> adj(n);
        for (int v = 1; v < n; v++) {
            adj[v].push_back(parent[v]);
            adj[parent[v]].push_back(v);
        }

        int best = 1;
        for (int start = 0; start < n; start++) {
            // Walk outwards from this start without turning back, keeping every step valid.
            unordered_map<int, int> count;  // how many nodes the walk from start to each reached node holds
            int longest = 1;                // the longest valid walk from this start
            vector<array<int, 3>> stack = {{start, -1, 1}};
            while (!stack.empty()) {
                auto [v, prev, length] = stack.back();
                stack.pop_back();
                count[v] = length;
                longest = max(longest, length);
                for (int w : adj[v]) {
                    if (w != prev && s[w] != s[v]) stack.push_back({w, v, length + 1});
                }
            }
            best = max(best, longest);
        }
        return best;
    }
};
