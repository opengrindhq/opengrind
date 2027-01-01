#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countRectangles(vector<vector<int>>& rectangles, vector<vector<int>>& points) {
        const int top = 100;  // heights are at most 100
        vector<int> tree(top + 1, 0);  // a Fenwick tree: how many added rectangles have each height
        auto add = [&](int h) {
            for (; h <= top; h += h & -h) tree[h]++;
        };
        auto countAtMost = [&](int y) {
            int total = 0;
            for (; y > 0; y -= y & -y) total += tree[y];
            return total;
        };

        vector<int> byLength(rectangles.size());
        iota(byLength.begin(), byLength.end(), 0);
        sort(byLength.begin(), byLength.end(), [&](int a, int b) { return rectangles[a][0] > rectangles[b][0]; });
        vector<int> byX(points.size());
        iota(byX.begin(), byX.end(), 0);
        sort(byX.begin(), byX.end(), [&](int a, int b) { return points[a][0] > points[b][0]; });

        vector<int> result(points.size(), 0);
        size_t k = 0;
        int joined = 0;
        for (int j : byX) {
            int x = points[j][0], y = points[j][1];
            while (k < byLength.size() && rectangles[byLength[k]][0] >= x) {
                add(rectangles[byLength[k]][1]);
                joined++;
                k++;
            }
            int lower = countAtMost(y - 1);  // joined, but below the point's y
            result[j] = joined - lower;
        }
        return result;
    }
};
