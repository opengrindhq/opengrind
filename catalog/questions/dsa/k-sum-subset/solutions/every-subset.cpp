#include <vector>
using namespace std;

class Solution {
public:
    int maxSubsetSum(vector<int>& arr, int k) {
        long long best = 0;
        int n = (int)arr.size();
        for (long long mask = 0; mask < (1LL << n); mask++) {
            long long total = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) total += arr[i];
            }
            if (total <= k && total > best) best = total;
        }
        return (int)best;
    }
};
