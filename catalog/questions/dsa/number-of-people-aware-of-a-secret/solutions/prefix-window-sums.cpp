#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int peopleAwareOfSecret(int n, int delay, int forget) {
        const long long MOD = 1000000007LL;
        vector<long long> learned(n + 1, 0), prefix(n + 1, 0);
        learned[1] = 1;
        prefix[1] = 1;
        for (int day = 2; day <= n; day++) {
            if (day - delay >= 1) {
                learned[day] = (prefix[day - delay] - prefix[max(0, day - forget)] + MOD) % MOD;
            }
            prefix[day] = (prefix[day - 1] + learned[day]) % MOD;
        }
        return (int)((prefix[n] - prefix[max(0, n - forget)] + MOD) % MOD);
    }
};
