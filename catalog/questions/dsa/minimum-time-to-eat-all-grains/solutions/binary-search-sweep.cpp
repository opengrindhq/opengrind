#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minTime(vector<int>& hens, vector<int>& grains) {
        sort(hens.begin(), hens.end());
        sort(grains.begin(), grains.end());
        int n = grains.size();

        // The first hen alone can walk to the first grain and then on to the last.
        long long lo = 0;
        long long hi = llabs((long long)hens[0] - grains[0]) + grains[n - 1] - grains[0];
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            int g = 0;  // how many grains, from the left, are eaten in mid seconds
            for (long long h : hens) {
                if (g == n) break;
                long long x = grains[g];  // the leftmost uneaten grain
                long long near = h - mid, far = h + mid;
                if (x < near) break;    // every later hen is even further from it
                if (x > far) continue;  // this hen can't help, but a later one may
                long long reach;
                if (x >= h) {
                    reach = far;
                } else {
                    long long d = h - x;
                    long long leftFirst = mid - 2 * d;     // seconds left once it is back home
                    long long rightFirst = (mid - d) / 2;  // each step out is walked back too
                    reach = h + max(leftFirst, rightFirst);
                }
                while (g < n && grains[g] <= reach) g++;
            }
            if (g == n) {
                hi = mid;  // more time works too; mid may still be the least
            } else {
                lo = mid + 1;  // less time fails too
            }
        }
        return (int)lo;
    }
};
