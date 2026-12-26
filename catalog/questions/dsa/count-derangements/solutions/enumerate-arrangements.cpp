#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int countDerangements(int n) {
        const long long MOD = 1000000007LL;
        // Items and places are both numbered from 0 here.
        vector<int> p(n);
        iota(p.begin(), p.end(), 0);
        long long total = 0;
        do {
            bool none = true;
            for (int i = 0; i < n; i++) {
                if (p[i] == i) none = false;
            }
            if (none) total++;
        } while (next_permutation(p.begin(), p.end()));
        return (int)(total % MOD);
    }
};
