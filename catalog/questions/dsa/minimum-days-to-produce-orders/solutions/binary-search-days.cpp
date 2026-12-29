#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minDays(vector<int>& times, long long orders) {
        // The fastest machine alone fills the order by day hi, so the answer is no later.
        long long lo = 1, hi = (long long)(*min_element(times.begin(), times.end())) * orders;
        while (lo < hi) {
            long long mid = lo + (hi - lo) / 2;
            long long made = 0;
            for (int i = 0; i < (int)times.size(); i++) {
                made += mid / times[i];     // whole items machine i has finished by day mid
                if (made >= orders) break;  // already enough, so the other machines needn't be counted
            }
            if (made >= orders) hi = mid;  // every later day is enough too; mid may still be the first
            else lo = mid + 1;             // every earlier day is too early as well
        }
        return lo;
    }
};
