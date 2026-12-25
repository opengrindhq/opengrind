#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long minProductSum(vector<int>& a, vector<int>& b) {
        int n = a.size();
        vector<int> picks(n);  // which value of a each position takes
        iota(picks.begin(), picks.end(), 0);
        long long best = -1;  // no order added up yet
        do {
            long long total = 0;
            for (int i = 0; i < n; i++) {
                total += (long long)a[picks[i]] * b[i];
            }
            if (best < 0 || total < best) best = total;
        } while (next_permutation(picks.begin(), picks.end()));
        return best;
    }
};
