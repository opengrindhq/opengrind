#include <vector>
using namespace std;

class Solution {
public:
    int countStrings(int n) {
        const long long MOD = 1000000007LL;
        // now[b][c] counts the valid strings so far with b b's and c c's.
        vector<vector<long long>> now(2, vector<long long>(3, 0));
        now[0][0] = 1;  // before the first letter: only the empty string
        for (int letter = 1; letter <= n; letter++) {
            vector<vector<long long>> before = now;
            now = vector<vector<long long>>(2, vector<long long>(3, 0));
            for (int b = 0; b < 2; b++)
                for (int c = 0; c < 3; c++) {
                    long long v = before[b][c];
                    if (v == 0) continue;
                    now[b][c] = (now[b][c] + v) % MOD;                         // add an a
                    if (b < 1) now[b + 1][c] = (now[b + 1][c] + v) % MOD;      // add a b
                    if (c < 2) now[b][c + 1] = (now[b][c + 1] + v) % MOD;      // add a c
                }
        }
        long long total = 0;
        for (int b = 0; b < 2; b++)
            for (int c = 0; c < 3; c++) total = (total + now[b][c]) % MOD;
        return (int)total;
    }
};
