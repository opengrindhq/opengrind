#include <vector>
using namespace std;

class Solution {
public:
    int countTilings(int n) {
        const long long MOD = 1000000007LL;
        vector<long long> f = {1, 1, 2};
        if (n <= 2) return (int)f[n];
        for (int i = 3; i <= n; i++) {
            f.push_back((f[i - 1] + f[i - 2] + 2 * f[i - 3]) % MOD);
        }
        return (int)f[n];
    }
};
