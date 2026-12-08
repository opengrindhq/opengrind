#include <vector>
using namespace std;

class Solution {
public:
    int firstDayBeenInAllRooms(vector<int>& nextVisit) {
        const long long MOD = 1000000007LL;
        int n = nextVisit.size();
        vector<long long> before(n + 1, 0);
        for (int i = 0; i + 1 < n; i++) {
            long long days = (2 + before[i] - before[nextVisit[i]] + MOD) % MOD;
            before[i + 1] = (before[i] + days) % MOD;
        }
        return (int)before[n - 1];
    }
};
