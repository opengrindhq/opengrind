#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestCyclicComponent(int n, vector<int>& sources, vector<int>& targets) {
        vector<vector<int>> adj(n);
        vector<bool> selfLoop(n, false);
        for (size_t e = 0; e < sources.size(); e++) {
            adj[sources[e]].push_back(targets[e]);
            if (sources[e] == targets[e]) selfLoop[sources[e]] = true;
        }
        vector<int> index(n, -1), low(n, 0), stk;
        vector<bool> onStack(n, false);
        vector<pair<int, int>> work;
        int counter = 0, best = 0;
        int written;  // the last low written on reaching a node or using an edge back
        for (int start = 0; start < n; start++) {
            if (index[start] != -1) continue;
            stk.push_back(start);
            onStack[start] = true;
            work.push_back(make_pair(start, 0));
            index[start] = low[start] = written = counter++;
            while (!work.empty()) {
                int v = work.back().first;
                int pos = work.back().second;
                if (pos < (int)adj[v].size()) {
                    work.back().second++;
                    int w = adj[v][pos];
                    if (index[w] == -1) {
                        stk.push_back(w);
                        onStack[w] = true;
                        work.push_back(make_pair(w, 0));
                        index[w] = low[w] = written = counter++;
                    } else if (onStack[w]) {
                        low[v] = written = min(low[v], index[w]);
                    }
                } else {
                    work.pop_back();
                    if (!work.empty()) {
                        int u = work.back().first;
                        low[u] = min(low[u], low[v]);
                    }
                    if (low[v] == index[v]) {
                        int size = 0, x;
                        do {
                            x = stk.back();
                            stk.pop_back();
                            onStack[x] = false;
                            size++;
                        } while (x != v);
                        bool cyclic = size > 1 || selfLoop[v];
                        if (cyclic && size > best) best = size;
                    }
                }
            }
        }
        return best;
    }
};
