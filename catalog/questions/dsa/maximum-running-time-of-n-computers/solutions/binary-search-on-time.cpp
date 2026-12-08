#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRunTime(int n, vector<int>& batteries) {
        long long total = 0;
        for (int b : batteries) total += b;
        long long lo = 0, hi = total / n;
        while (lo < hi) {
            long long mid = (lo + hi + 1) / 2;
            long long usable = 0;
            for (int b : batteries) usable += min<long long>(b, mid);
            if (usable >= n * mid) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
