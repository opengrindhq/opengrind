#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    double separateSquares(vector<vector<int>>& squares) {
        // The width the line cuts through changes only at the bottom and top edges of the squares.
        long long total = 0;
        map<long long, long long> widthChange;
        for (auto& s : squares) {
            long long bottom = s[1], side = s[2];
            long long top = bottom + side;
            total += side * side;
            widthChange[bottom] += side;
            widthChange[top] -= side;
        }
        vector<pair<long long, long long>> heights(widthChange.begin(), widthChange.end());
        double half = total / 2.0;
        long long width = 0, below = 0;
        for (size_t i = 0; i + 1 < heights.size(); i++) {
            long long low = heights[i].first, high = heights[i + 1].first;
            long long change = heights[i].second;
            width += change;
            long long tall = high - low;
            long long gain = width * tall;
            if (below + gain >= half) {
                // Half is reached inside this stretch, where the area grows by `width` for each unit up.
                double missing = half - below;
                double climb = missing / width;
                double line = low + climb;
                return line;
            }
            below += gain;
        }
        return (double)heights.back().first;
    }
};
