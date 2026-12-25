#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxArea(int h, int w, vector<int>& horizontalCuts, vector<int>& verticalCuts) {
        long long tallest = widestGap(h, horizontalCuts);
        long long widest = widestGap(w, verticalCuts);
        long long area = tallest * widest;
        return (int)(area % MOD);
    }

private:
    static const long long MOD = 1000000007LL;

    static int widestGap(int length, const vector<int>& cuts) {
        vector<int> points(cuts);
        points.insert(points.begin(), 0);
        points.push_back(length);
        int best = 0;
        for (size_t i = 1; i < points.size(); i++) {
            int end = points[i];
            int start = 0;
            for (int point : points) {
                if (point < end) start = max(start, point);
            }
            int gap = end - start;
            best = max(best, gap);
        }
        return best;
    }
};
