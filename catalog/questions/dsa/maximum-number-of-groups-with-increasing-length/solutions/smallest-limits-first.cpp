#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIncreasingGroups(vector<int>& usageLimits) {
        vector<int> limits(usageLimits);
        sort(limits.begin(), limits.end());
        long long total = 0;  // uses seen so far
        long long groups = 0;
        for (int limit : limits) {
            total += limit;
            long long needed = (groups + 1) * (groups + 2) / 2;  // uses in groups of 1, 2, ..., groups + 1
            if (total >= needed) groups++;  // one number never adds more than one group
        }
        return (int)groups;
    }
};
