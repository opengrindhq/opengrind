#include <algorithm>
#include <climits>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool isRectangleCover(vector<vector<int>>& rectangles) {
        long long area = 0;
        int left = INT_MAX, bottom = INT_MAX, right = INT_MIN, top = INT_MIN;
        // One number for each point: coordinates run from -100000 to 100000.
        auto point = [](long long x, long long y) { return (x + 100000) * 200001 + (y + 100000); };
        unordered_set<long long> vertices;
        for (const vector<int>& r : rectangles) {
            int x1 = r[0], y1 = r[1], x2 = r[2], y2 = r[3];
            area += (long long)(x2 - x1) * (y2 - y1);
            left = min(left, x1);
            bottom = min(bottom, y1);
            right = max(right, x2);
            top = max(top, y2);
            // A corner seen an even number of times drops out; in an exact fill only the box's four outer corners stay.
            for (long long p : {point(x1, y1), point(x1, y2), point(x2, y1), point(x2, y2)}) {
                if (vertices.count(p)) vertices.erase(p);
                else vertices.insert(p);
            }
        }
        unordered_set<long long> outer{point(left, bottom), point(left, top), point(right, bottom), point(right, top)};
        long long boxArea = (long long)(right - left) * (top - bottom);
        return area == boxArea && vertices == outer;
    }
};
