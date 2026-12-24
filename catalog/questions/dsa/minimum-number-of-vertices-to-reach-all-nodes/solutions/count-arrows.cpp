#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSmallestSetOfVertices(int n, vector<vector<int>>& edges) {
        vector<int> arrowsIn(n, 0);
        for (auto& e : edges) {
            int v = e[1];
            arrowsIn[v]++;
        }
        vector<int> starts;
        for (int node = 0; node < n; node++) {
            if (arrowsIn[node] == 0) starts.push_back(node);
        }
        return starts;
    }
};
