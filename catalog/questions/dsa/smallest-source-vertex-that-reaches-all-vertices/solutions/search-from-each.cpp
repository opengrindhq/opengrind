#include <vector>
using namespace std;

class Solution {
public:
    int smallestSourceVertex(int n, vector<vector<int>>& edges) {
        vector<vector<int>> out(n);
        for (auto& e : edges) {
            out[e[0]].push_back(e[1]);
        }
        for (int start = 0; start < n; start++) {
            vector<bool> seen(n, false);
            seen[start] = true;
            vector<int> todo = {start};
            int count = 1;
            while (!todo.empty()) {
                int u = todo.back();
                todo.pop_back();
                for (int w : out[u]) {
                    if (!seen[w]) {
                        seen[w] = true;
                        count++;
                        todo.push_back(w);
                    }
                }
            }
            if (count == n) return start;
        }
        return -1;
    }
};
