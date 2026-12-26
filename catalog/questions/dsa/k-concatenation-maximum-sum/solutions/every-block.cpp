#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kConcatenationMaxSum(vector<int>& arr, int k) {
        const long long MOD = 1000000007LL;
        vector<int> values;
        values.reserve(arr.size() * k);
        for (int c = 0; c < k; c++) {
            values.insert(values.end(), arr.begin(), arr.end());
        }
        long long best = 0;  // the empty block
        for (size_t start = 0; start < values.size(); start++) {
            long long total = 0;
            long long fromHere = 0;  // largest sum of a block from this start, the empty block included
            for (size_t end = start; end < values.size(); end++) {
                total += values[end];
                fromHere = max(fromHere, total);
            }
            best = max(best, fromHere);
        }
        return (int)(best % MOD);
    }
};
