#include <vector>
using namespace std;

class Solution {
public:
    int countSubsets(vector<int>& arr, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(k + 1, 0);
        ways[0] = 1;  // the empty choice makes 0
        for (int value : arr) {
            // Walk the totals downwards, so each position is used at most once.
            for (int total = k; total >= value; total--) {
                int rest = total - value;
                long long skip = ways[total];  // the subsets without this value
                long long take = ways[rest];   // the subsets with it
                ways[total] = (skip + take) % MOD;
            }
        }
        return (int)ways[k];
    }
};
