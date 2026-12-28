#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double maxEqualLevel(vector<int>& buckets, int loss) {
        vector<int> b = buckets;
        sort(b.begin(), b.end());
        int n = b.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + b[i];
        double keep = (100 - loss) / 100.0;
        double lo = 0, hi = b[n - 1];
        for (int iter = 0; iter < 100; iter++) {
            double mid = (lo + hi) / 2;
            int below = lower_bound(b.begin(), b.end(), mid) - b.begin();
            int above = upper_bound(b.begin(), b.end(), mid) - b.begin();
            int higher = n - above;
            long long lowWater = prefix[below];
            long long highWater = prefix[n] - prefix[above];
            double deficit = below * mid - lowWater;
            double surplus = highWater - higher * mid;
            double arrives = surplus * keep; // the rest leaks on the way
            if (arrives >= deficit) lo = mid; else hi = mid;
        }
        return lo;
    }
};
