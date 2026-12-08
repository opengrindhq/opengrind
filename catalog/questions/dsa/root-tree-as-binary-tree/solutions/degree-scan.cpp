#include <vector>
using namespace std;

class Solution {
public:
    int findRoot(int n, vector<vector<int>>& edges) {
        vector<int> degree(n, 0);
        for (auto& e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
        }
        for (int node = 0; node < n; node++) {
            if (degree[node] <= 2) return node;
        }
        return -1;
    }
};
