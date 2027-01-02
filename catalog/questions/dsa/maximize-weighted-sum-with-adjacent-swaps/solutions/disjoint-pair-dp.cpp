#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxWeightedSum(vector<int>& arr) {
        int n = arr.size();
        long long total = 0;
        for (int i = 0; i < n; i++) total += (long long)arr[i] * (i + 1);
        // gain[k]: the largest gain from swaps among the first k values
        vector<long long> gain(n + 1, 0);
        for (int k = 2; k <= n; k++) {
            long long before = arr[k - 2], value = arr[k - 1];
            long long change = before - value;  // what swapping the last two adds
            long long rest = gain[k - 2];  // that swap uses both of them
            long long swap = rest + max(0LL, change);
            long long leave = gain[k - 1];
            gain[k] = max(leave, swap);
        }
        return total + gain[n];
    }
};
