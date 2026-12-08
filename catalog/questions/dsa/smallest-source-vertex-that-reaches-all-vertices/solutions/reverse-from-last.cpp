#include <vector>
using namespace std;

class Solution {
public:
    int smallestSourceVertex(int n, vector<vector<int>>& edges) {
        vector<vector<int>> out(n), back(n);
        for (auto& e : edges) {
            out[e[0]].push_back(e[1]);
            back[e[1]].push_back(e[0]);
        }

        // One depth-first pass over every vertex, written without recursion. The last vertex to finish is the candidate.
        vector<bool> seen(n, false);
        vector<int> nxt(n, 0);
        int last = 0;
        for (int root = 0; root < n; root++) {
            if (seen[root]) continue;
            seen[root] = true;
            vector<int> stack = {root};
            while (!stack.empty()) {
                int u = stack.back();
                if (nxt[u] < (int)out[u].size()) {
                    int w = out[u][nxt[u]++];
                    if (!seen[w]) {
                        seen[w] = true;
                        stack.push_back(w);
                    }
                } else {
                    stack.pop_back();
                    last = u;
                }
            }
        }

        auto reach = [n](int start, vector<vector<int>>& adj) {
            vector<bool> mark(n, false);
            mark[start] = true;
            vector<int> todo = {start};
            while (!todo.empty()) {
                int u = todo.back();
                todo.pop_back();
                for (int w : adj[u]) {
                    if (!mark[w]) {
                        mark[w] = true;
                        todo.push_back(w);
                    }
                }
            }
            return mark;
        };

        vector<bool> forward = reach(last, out);
        for (bool ok : forward) {
            if (!ok) return -1;
        }
        // Every vertex that reaches the candidate also reaches everything, so the smallest one is the answer.
        vector<bool> canReach = reach(last, back);
        for (int v = 0; v < n; v++) {
            if (canReach[v]) return v;
        }
        return -1;
    }
};
