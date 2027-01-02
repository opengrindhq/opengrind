#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxWeightedSum(vector<int>& arr) {
        int n = arr.size();
        long long total = 0;
        for (int i = 0; i < n; i++) total += (long long)arr[i] * (i + 1);
        return total + bestFrom(arr, 0);
    }

private:
    // The largest gain from swaps among the values from index i on.
    long long bestFrom(const vector<int>& arr, int i) {
        if (i >= (int)arr.size() - 1) {
            return 0;  // one value or none: no pair to swap
        }
        long long rest = bestFrom(arr, i + 2);  // swapping i and i + 1 uses both
        long long change = (long long)arr[i] - arr[i + 1];
        long long swap = rest + change;
        long long leave = bestFrom(arr, i + 1);
        long long best = max(leave, swap);
        return best;
    }
};
