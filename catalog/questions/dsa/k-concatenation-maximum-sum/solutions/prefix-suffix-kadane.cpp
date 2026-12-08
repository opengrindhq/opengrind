#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kConcatenationMaxSum(vector<int>& arr, int k) {
        const long long MOD = 1000000007LL;
        if (k == 1) {
            return (int)(bestBlock(arr) % MOD);
        }
        long long total = 0, prefix = 0, bestPrefix = 0;
        for (int x : arr) {
            total += x;
            prefix += x;
            bestPrefix = max(bestPrefix, prefix);
        }
        long long suffix = 0, bestSuffix = 0;
        for (int i = (int)arr.size() - 1; i >= 0; i--) {
            suffix += arr[i];
            bestSuffix = max(bestSuffix, suffix);
        }
        long long across = bestPrefix + bestSuffix + (k - 2LL) * max(total, 0LL);
        vector<int> twice(arr);
        twice.insert(twice.end(), arr.begin(), arr.end());
        return (int)(max(bestBlock(twice), across) % MOD);
    }

private:
    // Largest sum of a block, the empty block included.
    static long long bestBlock(const vector<int>& values) {
        long long best = 0, current = 0;
        for (int x : values) {
            current = max(0LL, current + x);
            best = max(best, current);
        }
        return best;
    }
};
