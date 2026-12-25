#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int kInversePairs(int n, int k) {
        const long long MOD = 1000000007LL;
        long long count = 0;
        vector<int> arrangement(n);
        iota(arrangement.begin(), arrangement.end(), 1);
        do {
            int pairs = 0;
            for (int i = 0; i < n; i++) {
                for (int j = i + 1; j < n; j++) {
                    if (arrangement[i] > arrangement[j]) pairs++;
                }
            }
            if (pairs == k) count++;
        } while (next_permutation(arrangement.begin(), arrangement.end()));
        return (int)(count % MOD);
    }
};
