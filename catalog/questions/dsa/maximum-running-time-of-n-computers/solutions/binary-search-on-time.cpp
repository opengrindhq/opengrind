#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRunTime(int n, vector<int>& batteries) {
        long long total = 0;
        for (int charge : batteries) total += charge;
        // Even with no charge wasted, the total shared by n computers lasts no longer than high.
        long long low = 0, high = total / n;
        while (low < high) {
            long long mid = (low + high + 1) / 2;  // rounded up, so that low = mid always moves
            // In a run of mid minutes a battery can serve for at most mid of them.
            long long usable = 0;
            for (int charge : batteries) usable += min<long long>(charge, mid);
            long long needed = n * mid;
            if (usable >= needed) {
                low = mid;  // mid works, so every shorter run does too; mid may still be the longest
            } else {
                high = mid - 1;  // mid is too long, so every longer run is too
            }
        }
        return low;
    }
};
