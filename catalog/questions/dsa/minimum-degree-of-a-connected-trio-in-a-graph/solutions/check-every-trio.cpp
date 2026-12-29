#include <vector>
using namespace std;

class Solution {
public:
    int minTrioDegree(int n, vector<vector<int>>& edges) {
        vector<vector<bool>> linked(n + 1, vector<bool>(n + 1, false));
        vector<int> deg(n + 1, 0);
        for (auto& e : edges) {
            linked[e[0]][e[1]] = linked[e[1]][e[0]] = true;
            deg[e[0]]++;
            deg[e[1]]++;
        }
        int best = -1;
        // a < b < c, so each set of three nodes is met once.
        for (int a = 1; a <= n - 2; a++) {
            for (int b = a + 1; b <= n - 1; b++) {
                if (!linked[a][b]) continue;
                for (int c = b + 1; c <= n; c++) {
                    bool joined = linked[a][c] && linked[b][c];
                    if (joined) {
                        int total = deg[a] + deg[b] + deg[c];
                        // The three edges inside the trio are each in the total twice.
                        int d = total - 6;
                        if (best == -1 || d < best) best = d;
                    }
                }
            }
        }
        return best;
    }
};
