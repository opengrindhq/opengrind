#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maxWidthOfVerticalArea(vector<vector<int>>& points) {
        vector<int> xs; // y never matters
        xs.reserve(points.size());
        for (const auto& p : points) {
            xs.push_back(p[0]);
        }
        sort(xs.begin(), xs.end());
        int best = 0;
        for (size_t i = 1; i < xs.size(); i++) {
            int left = xs[i - 1];
            int right = xs[i];
            int gap = right - left; // neighbours in order, so nothing is between them
            best = max(best, gap);
        }
        return best;
    }
};
