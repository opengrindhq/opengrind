#include <vector>
using namespace std;

class Solution {
public:
    int countTriangles(vector<vector<int>>& adj) {
        int n = adj.size();
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                if (!adj[i][j]) continue;
                for (int k = j + 1; k < n; k++) {
                    if (adj[j][k] && adj[i][k]) count++;
                }
            }
        }
        return count;
    }
};
