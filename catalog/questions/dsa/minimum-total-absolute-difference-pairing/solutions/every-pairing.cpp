#include <algorithm>
#include <cstdlib>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long minAbsorbedEnergy(vector<int>& first, vector<int>& second) {
        int n = first.size();
        vector<int> perm(n);  // which position of second each value of first takes
        iota(perm.begin(), perm.end(), 0);
        vector<int> partners(n);
        vector<long long> costs(n);
        long long best = -1;  // no pairing added up yet
        do {
            long long total = 0;
            for (int i = 0; i < n; i++) {
                partners[i] = second[perm[i]];
                costs[i] = abs((long long)first[i] - partners[i]);
                total += costs[i];
            }
            if (best < 0 || total < best) best = total;
        } while (next_permutation(perm.begin(), perm.end()));
        return best;
    }
};
