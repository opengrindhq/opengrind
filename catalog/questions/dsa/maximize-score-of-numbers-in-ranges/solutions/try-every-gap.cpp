#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPossibleScore(vector<int>& start, int d) {
        vector<long long> points(start.begin(), start.end());
        sort(points.begin(), points.end());
        int n = points.size();
        long long widest = (points[n - 1] + d - points[0]) / (n - 1);  // an even share of the whole span
        long long best = 0;
        for (long long gap = 0; gap <= widest; gap++) {
            vector<long long> picks = {points[0]};
            for (int i = 1; i < n; i++) {
                long long last = picks.back();
                long long least = last + gap;  // anything lower is too close to the last pick
                long long end = points[i] + d;
                long long pick = max(points[i], least);
                if (pick > end) break;
                picks.push_back(pick);
            }
            if ((int)picks.size() == n) best = gap;  // wider than every gap that fit before it
        }
        return (int)best;
    }
};
