#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxArea(int h, int w, vector<int>& horizontalCuts, vector<int>& verticalCuts) {
        long long product = widestGap(h, horizontalCuts) * widestGap(w, verticalCuts);
        return (int)(product % MOD);
    }

private:
    static const long long MOD = 1000000007LL;

    static long long widestGap(int length, const vector<int>& cuts) {
        vector<int> points(cuts);
        sort(points.begin(), points.end());
        long long best = 0;
        long long previous = 0;
        for (int cut : points) {
            best = max(best, cut - previous);
            previous = cut;
        }
        return max(best, length - previous);
    }
};
