#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRadius(vector<int>& positions, int k) {
        vector<long long> pts(positions.begin(), positions.end());
        sort(pts.begin(), pts.end());
        int n = pts.size();
        auto bombsNeeded = [&](long long r) {
            int count = 0;
            int i = 0;
            while (i < n) {
                count++;
                long long reach = pts[i] + 2 * r;
                while (i < n && pts[i] <= reach) i++;
            }
            return count;
        };
        long long lo = 0, hi = pts[n - 1] - pts[0];
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            if (bombsNeeded(mid) <= k) hi = mid;
            else lo = mid + 1;
        }
        return (int)lo;
    }
};
