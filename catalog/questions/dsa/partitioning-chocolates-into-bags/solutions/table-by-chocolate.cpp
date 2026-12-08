#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(int n, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> prev(k + 1, 0);
        prev[0] = 1;
        for (int i = 1; i <= n; i++) {
            vector<long long> cur(k + 1, 0);
            for (int j = 1; j <= min(i, k); j++) {
                cur[j] = (j * prev[j] + prev[j - 1]) % MOD;
            }
            prev = cur;
        }
        return (int)prev[k];
    }
};
