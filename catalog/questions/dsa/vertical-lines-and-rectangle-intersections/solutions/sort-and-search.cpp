#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countIntersections(vector<int>& lines, vector<vector<int>>& rects) {
        vector<int> xs = lines;
        sort(xs.begin(), xs.end());
        long long total = 0;
        for (auto& r : rects) {
            long long inside = (long long)(lower_bound(xs.begin(), xs.end(), r[2]) - upper_bound(xs.begin(), xs.end(), r[0]));
            total += 2 * inside;
        }
        return total;
    }
};
