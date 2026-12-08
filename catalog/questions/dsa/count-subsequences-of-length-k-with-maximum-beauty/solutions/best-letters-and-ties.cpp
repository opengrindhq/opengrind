#include <algorithm>
#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countKSubsequencesWithMaxBeauty(string s, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> freq(26, 0);
        for (char ch : s) freq[ch - 'a']++;
        vector<long long> counts;
        for (long long f : freq) {
            if (f > 0) counts.push_back(f);
        }
        sort(counts.begin(), counts.end(), greater<long long>());
        if ((int)counts.size() < k) return 0;
        long long cutoff = counts[k - 1];
        long long ways = 1;
        int above = 0;
        int ties = 0;
        for (long long c : counts) {
            if (c > cutoff) {
                ways = ways * c % MOD;
                above++;
            } else if (c == cutoff) {
                ties++;
            }
        }
        int need = k - above;
        // Choose which tied letters fill the remaining places: C(ties, need), done with Pascal's rule.
        vector<vector<long long>> choose(ties + 1, vector<long long>(need + 1, 0));
        for (int i = 0; i <= ties; i++) {
            choose[i][0] = 1;
            for (int j = 1; j <= min(i, need); j++) {
                choose[i][j] = (choose[i - 1][j - 1] + (j <= i - 1 ? choose[i - 1][j] : 0)) % MOD;
            }
        }
        long long power = 1;
        for (int t = 0; t < need; t++) power = power * cutoff % MOD;
        return (int)(ways * choose[ties][need] % MOD * power % MOD);
    }
};
