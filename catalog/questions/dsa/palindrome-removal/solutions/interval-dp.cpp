#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& arr) {
        int n = arr.size();
        const int INF = 1000000000;
        vector<vector<int>> f(n, vector<int>(n, 0));
        vector<vector<int>> s(n, vector<int>(n, 0));
        vector<vector<int>> u(n, vector<int>(n, INF));
        vector<vector<int>> p(n, vector<int>(n, INF));
        auto clear = [&](int a, int b) { return a > b ? 0 : f[a][b]; };
        for (int len = 1; len <= n; len++) {
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                if (i < j) {
                    int best = clear(i + 1, j - 1);
                    for (int k = i + 1; k < j; k++) best = min(best, clear(i + 1, k - 1) + u[k][j]);
                    s[i][j] = best;
                }
                int best = INF;
                for (int l = i; l < j; l++)
                    if (arr[l] == arr[i]) best = min(best, s[i][l] + clear(l + 1, j - 1));
                u[i][j] = best;
                if (i == j) p[i][j] = 1;
                else if (arr[i] == arr[j]) p[i][j] = 1 + s[i][j];
                best = INF;
                for (int k = i; k <= j; k++) best = min(best, p[i][k] + clear(k + 1, j));
                f[i][j] = best;
            }
        }
        return f[0][n - 1];
    }
};
