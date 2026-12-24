#include <algorithm>
#include <climits>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isRectangleCover(vector<vector<int>>& rectangles) {
        long long area = 0;
        int left = INT_MAX, bottom = INT_MAX, right = INT_MIN, top = INT_MIN;
        set<pair<int, int>> vertices;
        for (const vector<int>& r : rectangles) {
            int x1 = r[0], y1 = r[1], x2 = r[2], y2 = r[3];
            area += (long long)(x2 - x1) * (y2 - y1);
            left = min(left, x1);
            bottom = min(bottom, y1);
            right = max(right, x2);
            top = max(top, y2);
            // A corner seen an even number of times drops out; in an exact fill only the box's four outer corners stay.
            for (const pair<int, int>& p : {make_pair(x1, y1), make_pair(x1, y2), make_pair(x2, y1), make_pair(x2, y2)}) {
                if (vertices.count(p)) vertices.erase(p);
                else vertices.insert(p);
            }
        }
        set<pair<int, int>> outer{{left, bottom}, {left, top}, {right, bottom}, {right, top}};
        long long boxArea = (long long)(right - left) * (top - bottom);
        return area == boxArea && vertices == outer;
    }
};
