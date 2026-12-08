#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minDays(vector<int>& times, long long orders) {
        long long lo = 1, hi = (long long)(*min_element(times.begin(), times.end())) * orders;
        while (lo < hi) {
            long long mid = lo + (hi - lo) / 2;
            long long made = 0;
            for (int t : times) {
                made += mid / t;
                if (made >= orders) break;
            }
            if (made >= orders) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
