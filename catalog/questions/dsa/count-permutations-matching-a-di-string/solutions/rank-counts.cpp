#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countDiPermutations(string s) {
        const long long MOD = 1000000007LL;
        // ways[j]: arrangements of the numbers placed so far whose last number has rank j among them.
        vector<long long> ways = {1};
        for (char letter : s) {
            int m = ways.size();
            // prefix[j]: the sum of the first j counts, so the ranks below j.
            vector<long long> prefix(m + 1, 0);
            for (int k = 0; k < m; k++) prefix[k + 1] = (prefix[k] + ways[k]) % MOD;
            long long whole = prefix[m];
            vector<long long> next(m + 1);
            for (int j = 0; j <= m; j++) {
                // A rise needs the ranks below j; a fall needs j or higher.
                next[j] = letter == 'I' ? prefix[j] : (whole - prefix[j] + MOD) % MOD;
            }
            ways = next;
        }
        long long total = 0;
        for (long long w : ways) total = (total + w) % MOD;
        return (int)total;
    }
};
