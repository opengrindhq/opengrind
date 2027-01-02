#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossible(int n, vector<vector<int>>& edges) {
        vector<unordered_set<int>> adj(n + 1);
        for (auto& e : edges) {
            adj[e[0]].insert(e[1]);
            adj[e[1]].insert(e[0]);
        }
        vector<int> odd;
        for (int v = 1; v <= n; v++) {
            if (adj[v].size() % 2 == 1) {
                odd.push_back(v);
            }
        }
        if (odd.empty()) {
            return true;
        }
        vector<vector<int>> missing;
        for (int a = 1; a <= n; a++) {
            for (int b = a + 1; b <= n; b++) {
                if (!adj[a].count(b)) {
                    missing.push_back({a, b});
                }
            }
        }
        for (size_t i = 0; i < missing.size(); i++) {
            // When j is i, only one edge is added.
            for (size_t j = i; j < missing.size(); j++) {
                vector<vector<int>> added = {missing[i]};
                if (j != i) {
                    added.push_back(missing[j]);
                }
                unordered_set<int> left(odd.begin(), odd.end());
                for (auto& newEdge : added) {
                    for (int end : newEdge) {
                        // A new edge flips each of its ends between odd and even.
                        if (left.count(end)) {
                            left.erase(end);
                        } else {
                            left.insert(end);
                        }
                    }
                }
                if (left.empty()) {
                    return true;
                }
            }
        }
        return false;
    }
};
