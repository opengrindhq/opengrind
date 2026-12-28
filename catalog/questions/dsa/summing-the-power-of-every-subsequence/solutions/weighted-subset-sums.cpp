#include <vector>
using namespace std;

class Solution {
public:
    int sumOfPower(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        // ways[s] counts the ways to pick a group that adds up to s, and a subsequence that holds the group.
        vector<long long> ways(k + 1, 0);
        ways[0] = 1;
        for (int x : nums) {
            // High to low, so ways[rest] still holds the count from before this x.
            for (int s = k; s >= 0; s--) {
                long long leftOut = 2 * ways[s];  // x is not in the group: it is in the subsequence, or in neither
                int rest = s - x;                 // what the group added up to before x joined it
                long long taken = rest >= 0 ? ways[rest] : 0;  // x is in the group, so it is in the subsequence too
                ways[s] = (leftOut + taken) % MOD;
            }
        }
        return (int)ways[k];
    }
};
