#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIncreasingGroups(vector<int>& usageLimits) {
        vector<long long> limits(usageLimits.begin(), usageLimits.end());
        sort(limits.begin(), limits.end());
        long long total = 0;
        long long groups = 0;
        for (long long limit : limits) {
            total += limit;
            if (total >= (groups + 1) * (groups + 2) / 2) groups++;
        }
        return (int)groups;
    }
};
