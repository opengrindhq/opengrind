#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int countPartitions(int n, int k) {
        const long long MOD = 1000000007LL;
        // table[total][groups]: ways to split total into that many groups, sizes never decreasing
        vector<vector<long long>> table(n + 1, vector<long long>(k + 1, 0));
        table[0][0] = 1;
        for (int total = 1; total <= n; total++) {
            for (int groups = 1; groups <= min(total, k); groups++) {
                long long startsWithOne = table[total - 1][groups - 1];  // drop the group of 1
                long long allBigger = table[total - groups][groups];  // take 1 from every group
                long long ways = (startsWithOne + allBigger) % MOD;
                table[total][groups] = ways;
            }
        }
        return (int)table[n][k];
    }
};
