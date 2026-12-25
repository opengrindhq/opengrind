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
            ways.assign(k + 1, 0);
            // The number `size` is the largest so far. It makes a pair with each number after it: 0 to `most` of them.
            int most = size - 1;
            for (int j = 0; j <= k; j++) {
                int low = max(0, j - most);
                long long total = 0;
                for (int before = low; before <= j; before++) {
                    total += old[before];
                }
                ways[j] = total % MOD;
            }
        }
        return (int)ways[k];
    }
};
