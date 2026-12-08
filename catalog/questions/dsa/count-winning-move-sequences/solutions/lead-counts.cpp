#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countWinningSequences(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        int width = 2 * n + 1, mid = n;
        vector<vector<long long>> dp(3, vector<long long>(width, 0));
        for (int b = 0; b < 3; b++) dp[b][mid + gain(b, code(s[0]))] = 1;
        for (int i = 1; i < n; i++) {
            int a = code(s[i]);
            vector<long long> total(width);
            for (int j = 0; j < width; j++) total[j] = (dp[0][j] + dp[1][j] + dp[2][j]) % MOD;
            vector<vector<long long>> nxt(3, vector<long long>(width, 0));
            for (int b = 0; b < 3; b++) {
                int g = gain(b, a);
                for (int j = 0; j < width; j++) {
                    int t = j + g;
                    if (t >= 0 && t < width) nxt[b][t] = (total[j] - dp[b][j] + MOD) % MOD;
                }
            }
            dp = nxt;
        }
        long long ans = 0;
        for (int b = 0; b < 3; b++)
            for (int j = mid + 1; j < width; j++) ans = (ans + dp[b][j]) % MOD;
        return (int)ans;
    }

private:
    static int code(char c) { return c == 'F' ? 0 : (c == 'W' ? 1 : 2); }
    static int gain(int b, int a) {
        int d = ((b - a) % 3 + 3) % 3;
        return d == 1 ? 1 : (d == 2 ? -1 : 0);
    }
};
