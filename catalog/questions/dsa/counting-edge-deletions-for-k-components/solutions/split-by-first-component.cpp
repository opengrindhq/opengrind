#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countEdgeDeletions(int n, int k, int m) {
        long long mod = m;
        vector<vector<long long>> binom(n + 1, vector<long long>(n + 1, 0));
        for (int i = 0; i <= n; i++) {
            binom[i][0] = 1 % mod;
            for (int j = 1; j <= i; j++) {
                binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % mod;
            }
        }
        vector<long long> graphs(n + 1);
        for (int s = 0; s <= n; s++) {
            graphs[s] = powMod(2, (long long)s * (s - 1) / 2, mod);
        }
        vector<long long> conn(n + 1, 0);
        for (int s = 1; s <= n; s++) {
            long long total = graphs[s];
            for (int t = 1; t < s; t++) {
                long long term = binom[s - 1][t - 1] * conn[t] % mod * graphs[s - t] % mod;
                total = (total - term + mod) % mod;
            }
            conn[s] = total;
        }
        vector<vector<long long>> ways(n + 1, vector<long long>(k + 1, 0));
        ways[0][0] = 1 % mod;
        for (int size = 1; size <= n; size++) {
            for (int comps = 1; comps <= min(k, size); comps++) {
                long long total = 0;
                for (int s = 1; s <= size; s++) {
                    long long term = binom[size - 1][s - 1] * conn[s] % mod * ways[size - s][comps - 1] % mod;
                    total = (total + term) % mod;
                }
                ways[size][comps] = total;
            }
        }
        long long answer = ways[n][k];
        if (k == 1) {
            answer = (answer - 1 + mod) % mod;
        }
        return (int)answer;
    }

private:
    static long long powMod(long long base, long long exp, long long mod) {
        long long result = 1 % mod;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
