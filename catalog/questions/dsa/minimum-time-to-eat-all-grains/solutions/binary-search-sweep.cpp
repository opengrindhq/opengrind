#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTime(vector<int>& hens, vector<int>& grains) {
        sort(hens.begin(), hens.end());
        sort(grains.begin(), grains.end());
        long long lo = 0, hi = 2000000000LL;
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            if (canFinish(hens, grains, mid)) hi = mid; else lo = mid + 1;
        }
        return (int)lo;
    }

private:
    bool canFinish(const vector<int>& hens, const vector<int>& grains, long long t) {
        size_t g = 0;
        for (long long h : hens) {
            if (g == grains.size()) break;
            long long x = grains[g];
            if (x < h - t) return false;
            long long reach;
            if (x >= h) {
                if (x - h > t) continue;
                reach = h + t;
            } else {
                long long d = h - x;
                reach = h + max(t - 2 * d, (t - d) / 2);
            }
            while (g < grains.size() && grains[g] <= reach) g++;
        }
        return g == grains.size();
    }
};
