#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& position, int m) {
        vector<int> spots = position;
        sort(spots.begin(), spots.end());
        int lo = 1, hi = spots.back() - spots.front();
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            int count = 1, last = spots.front();
            for (size_t i = 1; i < spots.size() && count < m; i++) {
                if (spots[i] - last >= mid) {
                    count++;
                    last = spots[i];
                }
            }
            if (count >= m) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
