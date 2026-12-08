#include <vector>
using namespace std;

class Solution {
public:
    int colorTheGrid(int m, int n) {
        const long long MOD = 1000000007LL;
        // A column is legal when no two cells in it match.
        vector<vector<int>> columns;
        int total = 1;
        for (int i = 0; i < m; i++) total *= 3;
        for (int code = 0; code < total; code++) {
            vector<int> col(m);
            int c = code;
            for (int i = 0; i < m; i++) {
                col[i] = c % 3;
                c /= 3;
            }
            bool ok = true;
            for (int i = 0; i + 1 < m; i++) {
                if (col[i] == col[i + 1]) ok = false;
            }
            if (ok) columns.push_back(col);
        }
        int v = columns.size();
        // Two columns can sit side by side when every row differs between them.
        vector<vector<int>> neighbours(v);
        for (int b = 0; b < v; b++) {
            for (int a = 0; a < v; a++) {
                bool ok = true;
                for (int i = 0; i < m; i++) {
                    if (columns[a][i] == columns[b][i]) ok = false;
                }
                if (ok) neighbours[b].push_back(a);
            }
        }
        vector<long long> dp(v, 1), next(v);
        for (int step = 1; step < n; step++) {
            for (int b = 0; b < v; b++) {
                long long sum = 0;
                for (int a : neighbours[b]) sum += dp[a];
                next[b] = sum % MOD;
            }
            dp = next;
        }
        long long answer = 0;
        for (long long x : dp) answer = (answer + x) % MOD;
        return (int)answer;
    }
};
