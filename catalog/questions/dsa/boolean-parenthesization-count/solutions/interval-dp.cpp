#include <vector>
#include <string>
using namespace std;

class Solution {
public:
    int countTrue(string exp) {
        const long long MOD = 1000000007LL;
        int n = ((int)exp.size() + 1) / 2;
        vector<vector<long long>> T(n, vector<long long>(n, 0)), F(n, vector<long long>(n, 0));
        for (int i = 0; i < n; i++) {
            if (exp[2 * i] == 'T') T[i][i] = 1; else F[i][i] = 1;
        }
        for (int len = 2; len <= n; len++) {
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                for (int k = i; k < j; k++) {
                    long long lt = T[i][k], lf = F[i][k], rt = T[k + 1][j], rf = F[k + 1][j];
                    long long total = (lt + lf) * (rt + rf) % MOD;
                    char op = exp[2 * k + 1];
                    long long t;
                    if (op == '&') t = lt * rt % MOD;
                    else if (op == '|') t = (total - lf * rf % MOD + MOD) % MOD;
                    else t = (lt * rf % MOD + lf * rt % MOD) % MOD;
                    T[i][j] = (T[i][j] + t) % MOD;
                    F[i][j] = (F[i][j] + total - t + MOD) % MOD;
                }
            }
        }
        return (int)T[0][n - 1];
    }
};
