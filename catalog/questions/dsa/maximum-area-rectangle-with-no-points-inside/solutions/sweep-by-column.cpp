#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // The latest line stored at the places lo up to hi - 1 of the tree's bottom row.
    int latestBetween(vector<int>& tree, int lo, int hi) {
        int latest = -1;
        while (lo < hi) {
            if (lo & 1) latest = max(latest, tree[lo++]);
            if (hi & 1) latest = max(latest, tree[--hi]);
            lo >>= 1;
            hi >>= 1;
        }
        return latest;
    }

public:
    long long maxRectangleArea(vector<int>& x_coord, vector<int>& y_coord) {
        int n = x_coord.size();
        vector<pair<int, int>> points(n);
        for (int k = 0; k < n; k++) points[k] = {x_coord[k], y_coord[k]};
        sort(points.begin(), points.end());
        vector<int> ys(y_coord);
        sort(ys.begin(), ys.end());
        ys.erase(unique(ys.begin(), ys.end()), ys.end());
        auto place = [&](int y) { return (int)(lower_bound(ys.begin(), ys.end(), y) - ys.begin()); };
        int size = 1;
        while (size < (int)ys.size()) size *= 2;
        // last holds, for each height, the latest line with a point there (-1 for none).
        // tree holds the same for each range of heights.
        vector<int> last(ys.size(), -1);
        vector<int> tree(2 * size, -1);
        long long best = -1;
        int start = 0;
        while (start < n) {
            int line = points[start].first;
            int end = start;
            while (end < n && points[end].first == line) end++;
            // Only neighbours on this line can form a right side.
            for (int k = start; k + 1 < end; k++) {
                int bottom = points[k].second, top = points[k + 1].second;
                int low = place(bottom), high = place(top);
                int left = last[low], leftTop = last[high];
                // Both left corners must be the latest points at their heights.
                if (left < 0 || leftTop != left) continue;
                // No height strictly between may have a point on the left line or after it.
                int between = latestBetween(tree, low + 1 + size, high + size);
                if (between >= left) continue;
                long long area = (long long)(line - left) * (top - bottom);
                best = max(best, area);
            }
            // Store the line only after its own pairs are checked.
            for (int k = start; k < end; k++) {
                int at = place(points[k].second);
                last[at] = line;
                for (int node = at + size; node > 0; node >>= 1) tree[node] = line;
            }
            start = end;
        }
        return best;
    }
};
