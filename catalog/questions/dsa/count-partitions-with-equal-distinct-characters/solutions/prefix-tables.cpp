#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        // ways[d][i]: cuts of the first i characters where every piece has exactly d distinct characters.
        vector<vector<long long>> ways(27, vector<long long>(n + 1, 0));
        for (int d = 1; d <= 26; d++) ways[d][0] = 1;
        for (int i = 1; i <= n; i++) {
            vector<bool> seen(26, false);
            int distinct = 0;
            // Walk the start of the last piece leftwards, so its distinct count grows one step at a time.
            for (int j = i - 1; j >= 0; j--) {
                int c = s[j] - 'a';
                if (!seen[c]) {
                    seen[c] = true;
                    distinct++;
                }
                long long before = ways[distinct][j];
                ways[distinct][i] = (ways[distinct][i] + before) % MOD;
            }
        }
        long long total = 0;
        for (int d = 1; d <= 26; d++) total = (total + ways[d][n]) % MOD;
        return (int)total;
    }
};
