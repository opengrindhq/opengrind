#include <vector>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int sumDistance(vector<int>& nums, string s, int d) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> pos(n);
        for (int i = 0; i < n; i++) {
            pos[i] = (long long)nums[i] + (s[i] == 'R' ? d : -d);
        }
        sort(pos.begin(), pos.end());

        long long total = 0, prefix = 0;
        for (int i = 0; i < n; i++) {
            // Distance from pos[i] to each earlier position, all added at once.
            total = (total + pos[i] * i - prefix) % MOD;
            prefix += pos[i];
        }
        return (int)total;
    }
};
