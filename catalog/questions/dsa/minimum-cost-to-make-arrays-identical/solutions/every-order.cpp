#include <algorithm>
#include <cstdlib>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& arr, vector<int>& brr, long long k) {
        int n = arr.size();
        vector<int> perm(n);  // which position of arr each place takes its value from
        iota(perm.begin(), perm.end(), 0);
        vector<int> order(n);
        long long best = -1;  // no order added up yet
        do {
            long long gapTotal = 0;
            for (int i = 0; i < n; i++) {
                order[i] = arr[perm[i]];
                gapTotal += llabs((long long)order[i] - brr[i]);
            }
            // Leaving arr as it is needs no payment. Any other order takes one rearrangement.
            long long payment = order == arr ? 0 : k;
            long long total = payment + gapTotal;
            if (best < 0 || total < best) best = total;
        } while (next_permutation(perm.begin(), perm.end()));
        return best;
    }
};
