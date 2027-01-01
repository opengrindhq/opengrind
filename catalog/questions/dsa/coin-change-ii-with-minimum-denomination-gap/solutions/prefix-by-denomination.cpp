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
            // m counts the coins at least gap smaller than ci: the only other coins allowed with ci
            int m = 0;
            while (m < n && c[m] <= ci - gap) m++;
            // row[s]: ways to reach s whose largest coin is ci
            vector<long long> row(target + 1, 0);
            prefix[i + 1] = prefix[i];
            for (int s = ci; s <= target; s++) {
                int left = s - ci;
                long long smaller = prefix[m][left];  // one ci, then only coins far enough below it
                long long again = row[left];  // one ci, and ci is still the largest of the rest
                row[s] = (smaller + again) % MOD;
                long long without = prefix[i][s];  // no ci at all
                long long total = (without + row[s]) % MOD;
                prefix[i + 1][s] = total;
            }
        }
        return (int)prefix[n][target];
    }
};
