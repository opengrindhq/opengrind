#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSmallestSetOfVertices(int n, vector<vector<int>>& edges) {
        vector<vector<int>> parents(n);
        for (auto& e : edges) parents[e[1]].push_back(e[0]);
        vector<int> starts;
        for (int v = 0; v < n; v++) {
            // Walk backwards from v over every node that leads into it.
            unordered_set<int> seen{v};
            vector<int> stack{v};
            while (!stack.empty()) {
                int w = stack.back();
                stack.pop_back();
                for (int p : parents[w]) {
                    if (seen.insert(p).second) stack.push_back(p);
                }
            }
            int others = (int)seen.size() - 1;
            if (others == 0) starts.push_back(v);
        }
        return starts;
    }
};
