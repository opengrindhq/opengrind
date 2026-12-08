#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxWeightedSum(vector<int>& arr) {
        int n = arr.size();
        long long total = 0;
        for (int i = 0; i < n; i++) total += (long long)arr[i] * (i + 1);
        vector<long long> gain(n + 1, 0);
        for (int k = 2; k <= n; k++) {
            long long swap = max(0LL, (long long)arr[k - 2] - arr[k - 1]);
            gain[k] = max(gain[k - 1], gain[k - 2] + swap);
        }
        return total + gain[n];
    }
};
