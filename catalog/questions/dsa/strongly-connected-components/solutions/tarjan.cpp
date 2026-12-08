#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countStrongComponents(int n, vector<vector<int>>& edges) {
        adj.assign(n, {});
        for (auto& e : edges) adj[e[0]].push_back(e[1]);
        index.assign(n, -1);
        low.assign(n, 0);
        onStack.assign(n, false);
        stk.clear();
        timer = 0;
        count = 0;
        for (int v = 0; v < n; v++) {
            if (index[v] == -1) visit(v);
        }
        return count;
    }

private:
    vector<vector<int>> adj;
    vector<int> index, low, stk;
    vector<bool> onStack;
    int timer, count;

    void visit(int v) {
        index[v] = low[v] = timer++;
        stk.push_back(v);
        onStack[v] = true;
        for (int to : adj[v]) {
            if (index[to] == -1) {
                visit(to);
                low[v] = min(low[v], low[to]);
            } else if (onStack[to]) {
                low[v] = min(low[v], index[to]);
            }
        }
        if (low[v] == index[v]) {
            count++;
            int w;
            do {
                w = stk.back();
                stk.pop_back();
                onStack[w] = false;
            } while (w != v);
        }
    }
};
