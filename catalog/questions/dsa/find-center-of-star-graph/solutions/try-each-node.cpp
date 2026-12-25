#include <vector>
using namespace std;

class Solution {
public:
    int findCenter(vector<vector<int>>& edges) {
        int n = edges.size() + 1;
        int needed = n - 1; // one edge to every other node
        for (int node = 1; node <= n; node++) {
            int touching = 0;
            for (auto& edge : edges) {
                if (edge[0] == node || edge[1] == node) touching++;
            }
            if (touching == needed) return node;
        }
        return -1;
    }
};
