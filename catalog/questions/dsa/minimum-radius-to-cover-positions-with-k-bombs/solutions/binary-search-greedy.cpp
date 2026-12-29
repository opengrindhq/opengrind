#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRadius(vector<int>& positions, int k) {
        vector<long long> pts(positions.begin(), positions.end());
        sort(pts.begin(), pts.end());
        int n = pts.size();
        auto placeBombs = [&](long long r) {
            vector<long long> bombs;
            int i = 0;
            while (i < n) {
                long long bomb = pts[i] + r;  // as far right as a bomb can go and still hit the leftmost enemy left
                bombs.push_back(bomb);
                long long reach = bomb + r;
                while (i < n && pts[i] <= reach) i++;
            }
            return bombs;
        };
        long long lo = 0, hi = pts[n - 1] - pts[0];
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            vector<long long> bombs = placeBombs(mid);
            if ((int)bombs.size() <= k) hi = mid;  // mid works, so every bigger power does too; mid may still be the smallest
            else lo = mid + 1;                     // mid is too small, so every smaller power is too
        }
        return (int)lo;
    }
};
