#include <vector>
using namespace std;

class Solution {
public:
    int sumOfPower(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(k + 1, 0);
        ways[0] = 1;
        for (int x : nums) {
            for (int s = k; s >= 0; s--) {
                long long taken = s >= x ? ways[s - x] : 0;
                ways[s] = (2 * ways[s] + taken) % MOD;
            }
        }
        return (int)ways[k];
    }
};
