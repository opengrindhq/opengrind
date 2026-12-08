#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countGappedCombinations(vector<int>& coins, int target, int gap) {
        const long long MOD = 1000000007LL;
        vector<int> c = coins;
        sort(c.begin(), c.end());
        int n = c.size();
        // prefix[j][t]: ways to reach t using only the first j coins, obeying the gap rule
        vector<vector<long long>> prefix(n + 1, vector<long long>(target + 1, 0));
        prefix[0][0] = 1;
        for (int i = 0; i < n; i++) {
            int ci = c[i];
            // m counts the coins at least gap smaller than ci: those are the only ones allowed with ci
            int m = 0;
            while (m < n && c[m] <= ci - gap) m++;
            // row[s]: ways to reach s whose largest coin is ci
            vector<long long> row(target + 1, 0);
            for (int s = ci; s <= target; s++) {
                row[s] = (prefix[m][s - ci] + row[s - ci]) % MOD;
            }
            for (int s = 0; s <= target; s++) {
                prefix[i + 1][s] = (prefix[i][s] + row[s]) % MOD;
            }
        }
        return (int)(prefix[n][target] % MOD);
    }
};
