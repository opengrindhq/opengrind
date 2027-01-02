#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPossibleScore(vector<int>& start, int d) {
        vector<long long> points(start.begin(), start.end());
        sort(points.begin(), points.end());
        int n = points.size();
        long long low = 0, high = (points[n - 1] + d - points[0]) / (n - 1);
        while (low < high) {
            long long gap = (low + high + 1) / 2;  // round up, so moving low onto gap always shrinks the range
            vector<long long> picks = {points[0]};
            for (int i = 1; i < n; i++) {
                long long last = picks.back();
                long long least = last + gap;  // anything lower is too close to the last pick
                long long end = points[i] + d;
                long long pick = max(points[i], least);
                if (pick > end) break;
                picks.push_back(pick);
            }
            if ((int)picks.size() == n) low = gap;  // the same picks suit every narrower gap; this one may still be the widest
            else high = gap - 1;  // too wide, so every wider gap is too
        }
        return (int)low;
    }
};
