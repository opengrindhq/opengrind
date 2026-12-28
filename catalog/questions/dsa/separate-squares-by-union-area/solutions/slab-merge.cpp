#include <algorithm>
#include <array>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    double separateSquares(vector<vector<int>>& squares) {
        // Cut the plane at every bottom and top edge. No square starts or ends inside a band between two cuts.
        vector<long long> heights;
        for (auto& s : squares) {
            heights.push_back(s[1]);
            heights.push_back((long long)s[1] + s[2]);
        }
        sort(heights.begin(), heights.end());
        heights.erase(unique(heights.begin(), heights.end()), heights.end());
        vector<array<long long, 3>> bands;  // {bottom, top, covered width}
        long long total = 0;
        for (size_t i = 0; i + 1 < heights.size(); i++) {
            long long bottom = heights[i], top = heights[i + 1];
            vector<pair<long long, long long>> spans;
            for (auto& s : squares) {
                if (s[1] <= bottom && top <= (long long)s[1] + s[2]) {
                    spans.push_back({s[0], (long long)s[0] + s[2]});
                }
            }
            sort(spans.begin(), spans.end());
            // Join the spans that overlap or touch into blocks, and add up the blocks' widths.
            long long width = 0;
            long long start = -1, end = -1;  // -1: no block yet
            for (auto& [left, right] : spans) {
                if (end == -1 || left > end) {
                    if (end != -1) width += end - start;
                    start = left;
                    end = right;
                } else {
                    end = max(end, right);
                }
            }
            if (end != -1) width += end - start;
            long long tall = top - bottom;
            long long area = width * tall;
            total += area;
            bands.push_back({bottom, top, width});
        }
        // Climb the bands until half of the covered area is below, then solve inside that band.
        double half = total / 2.0;
        long long below = 0;
        for (auto& [low, high, covered] : bands) {
            long long gain = covered * (high - low);
            if (below + gain >= half) {
                double missing = half - below;
                double height = low + missing / covered;
                return height;
            }
            below += gain;
        }
        return (double)heights.back();
    }
};
