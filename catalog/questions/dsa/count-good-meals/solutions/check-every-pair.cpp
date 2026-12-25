#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& deliciousness) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        int n = deliciousness.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int s = deliciousness[i] + deliciousness[j];
                // A power of two has exactly one bit set; zero has none.
                if (s > 0 && (s & (s - 1)) == 0) total++;
            }
        }
        return (int)(total % MOD);
    }
};
