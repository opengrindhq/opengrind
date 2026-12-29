#include <vector>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int sumDistance(vector<int>& nums, string s, int d) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> ends(n);
        for (int i = 0; i < n; i++) {
            ends[i] = (long long)nums[i] + (s[i] == 'R' ? d : -d);
        }
        sort(ends.begin(), ends.end());

        long long total = 0;
        long long prefix = 0;  // the sum of the earlier ends
        for (int i = 0; i < n; i++) {
            long long p = ends[i];
            // The distance from p to every earlier end, all at once.
            long long block = p * i;
            long long added = block - prefix;
            total = (total + added) % MOD;
            prefix += p;
        }
        return (int)total;
    }
};
