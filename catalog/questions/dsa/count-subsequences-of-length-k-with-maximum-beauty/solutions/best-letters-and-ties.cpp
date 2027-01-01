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
        long long cutoff = counts[k - 1];  // the count of the k-th best letter
        long long ways = 1;
        int above = 0;
        int ties = 0;
        for (long long count : freq) {
            if (count > cutoff) {  // every best choice uses this letter
                ways = ways * count % MOD;
                above++;
            } else if (count == cutoff) {  // this letter may fill one of the remaining places
                ties++;
            }
        }
        int need = k - above;
        // choose[i][j]: the ways to take j of the first i tied letters.
        vector<vector<long long>> choose(ties + 1, vector<long long>(need + 1, 0));
        choose[0][0] = 1;
        for (int i = 1; i <= ties; i++) {
            choose[i][0] = 1;
            for (int j = 1; j <= min(i, need); j++) {
                long long leave = choose[i - 1][j];
                long long take = choose[i - 1][j - 1];
                choose[i][j] = (leave + take) % MOD;
            }
        }
        long long sets = choose[ties][need];
        long long power = 1;  // each tied letter taken can sit at any of its positions
        for (int t = 0; t < need; t++) power = power * cutoff % MOD;
        return (int)(ways * sets % MOD * power % MOD);
    }
};
