#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves2(vector<int>& nums) {
        long long best = LLONG_MAX;
        // One of the numbers in the list is always a best target, so try each one.
        for (long long target : nums) {
            long long total = 0;
            for (long long x : nums) {
                long long walk = llabs(x - target);
                total += walk;
            }
            best = min(best, total);
        }
        return best;
    }
};
