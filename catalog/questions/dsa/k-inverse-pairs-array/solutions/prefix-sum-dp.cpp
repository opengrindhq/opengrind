#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kInversePairs(int n, int k) {
        const long long MOD = 1000000007LL;
        // ways[j] is how many arrangements of the numbers so far have j inverse pairs.
        // The number 1 alone has one arrangement, with no pairs.
        vector<long long> single(k + 1, 0);
        single[0] = 1;
        vector<long long> ways = single;
        for (int size = 2; size <= n; size++) {
            vector<long long> old = ways;
            // running[i] is the sum of the first i counts of the old row.
            vector<long long> running(k + 2, 0);
            for (int j = 0; j <= k; j++) {
                running[j + 1] = running[j] + old[j];
            }
            ways.assign(k + 1, 0);
            // The number `size` is the largest so far. It makes a pair with each number after it: 0 to `most` of them.
            int most = size - 1;
            for (int j = 0; j <= k; j++) {
                // So the arrangement without it had from `low` to j pairs.
                int low = max(0, j - most);
                long long whole = running[j + 1];
                long long cut = running[low];
                // Adding MOD keeps this right even if you reduce the running totals too.
                ways[j] = ((whole - cut) % MOD + MOD) % MOD;
            }
        }
        return (int)ways[k];
    }
};
