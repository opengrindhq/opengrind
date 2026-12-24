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
        for (int v = 0; v < n; v++) {
            if (arrowsIn[v] == 0) starts.push_back(v);
        }
        return starts;
    }
};
