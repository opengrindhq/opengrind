#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> getAncestors(int n, vector<vector<int>>& edges) {
        vector<vector<int>> children(n);
        for (auto& e : edges) children[e[0]].push_back(e[1]);
        vector<vector<int>> answer;
        for (int v = 0; v < n; v++) {
            vector<int> row;
            for (int u = 0; u < n; u++) {
                if (u == v) continue;
                // Search forward from u, and see whether v is reached.
                vector<bool> seen(n, false);
                seen[u] = true;
                vector<int> stack = {u};
                bool found = false;
                while (!stack.empty() && !found) {
                    int node = stack.back();
                    stack.pop_back();
                    for (int c : children[node]) {
                        if (c == v) {
                            found = true;
                            break;
                        }
                        if (!seen[c]) {
                            seen[c] = true;
                            stack.push_back(c);
                        }
                    }
                }
                if (found) row.push_back(u);
            }
            answer.push_back(row);
        }
        return answer;
    }
};
