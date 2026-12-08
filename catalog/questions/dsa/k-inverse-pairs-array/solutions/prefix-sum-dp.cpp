#include <vector>
using namespace std;

class Solution {
public:
    int kInversePairs(int n, int k) {
        const long long MOD = 1000000007LL;
        // ways[j] counts the arrangements so far with j inverse pairs.
        vector<long long> ways(k + 1, 0);
        ways[0] = 1;
        for (int size = 2; size <= n; size++) {
            // Adding `size` at the end creates t pairs, t from 0 to size - 1: sum the window of old counts.
            vector<long long> running(k + 2, 0);
            for (int j = 0; j <= k; j++) {
                running[j + 1] = running[j] + ways[j];
            }
            vector<long long> next(k + 1, 0);
            for (int j = 0; j <= k; j++) {
                int low = max(0, j - (size - 1));
                next[j] = ((running[j + 1] - running[low]) % MOD + MOD) % MOD;
            }
            ways = next;
        }
        return (int)ways[k];
    }
};
