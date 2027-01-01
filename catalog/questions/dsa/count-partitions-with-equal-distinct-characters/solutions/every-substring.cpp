#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(string s) {
        const int MOD = 1000000007;
        int n = s.size();
        int total = 0;
        for (int d = 1; d <= 26; d++) {
            // f[i]: cuts of the first i characters where every piece has exactly d distinct characters.
            vector<int> f(n + 1, 0);
            f[0] = 1;
            for (int i = 1; i <= n; i++) {
                for (int j = 0; j < i; j++) {
                    // The last piece runs from j to i - 1. Count its distinct characters from scratch.
                    int distinct = unordered_set<char>(s.begin() + j, s.begin() + i).size();
                    if (distinct == d) {
                        f[i] = (f[i] + f[j]) % MOD;
                    }
                }
            }
            total = (total + f[n]) % MOD;
        }
        return total;
    }
};
