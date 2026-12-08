#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countDiPermutations(string s) {
        const long long MOD = 1000000007LL;
        vector<long long> ways = {1};
        for (char c : s) {
            int m = ways.size();
            vector<long long> prefix(m + 1, 0);
            for (int k = 0; k < m; k++) prefix[k + 1] = (prefix[k] + ways[k]) % MOD;
            vector<long long> next(m + 1);
            for (int j = 0; j <= m; j++) {
                next[j] = c == 'I' ? prefix[j] : (prefix[m] - prefix[j] + MOD) % MOD;
            }
            ways = next;
        }
        long long total = 0;
        for (long long w : ways) total = (total + w) % MOD;
        return (int)total;
    }
};
