#include <vector>
#include <string>
#include <cstdlib>
using namespace std;

class Solution {
public:
    int sumDistance(vector<int>& nums, string s, int d) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        // Walk every robot straight on, as if nobody ever turned around.
        vector<long long> ends(n);
        for (int i = 0; i < n; i++) {
            ends[i] = (long long)nums[i] + (s[i] == 'R' ? d : -d);
        }
        long long total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long long gap = llabs(ends[i] - ends[j]);
                total = (total + gap) % MOD;
            }
        }
        return (int)total;
    }
};
