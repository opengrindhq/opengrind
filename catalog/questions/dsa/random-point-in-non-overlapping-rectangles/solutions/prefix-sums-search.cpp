#include <algorithm>
#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(vector<vector<int>>& rects) : rects(rects), rng(random_device{}()) {
        long long total = 0;
        for (auto& r : rects) {
            total += (long long)(r[2] - r[0] + 1) * (r[3] - r[1] + 1);
            totals.push_back(total);  // covered points up to and including this rectangle
        }
    }

    vector<int> pick() {
        uniform_int_distribution<long long> draw(0, totals.back() - 1);
        long long r = draw(rng);
        // The first rectangle whose running total is above r holds the point.
        int i = upper_bound(totals.begin(), totals.end(), r) - totals.begin();
        const vector<int>& rect = rects[i];
        long long offset = r - (i > 0 ? totals[i - 1] : 0);
        long long width = rect[2] - rect[0] + 1;
        int across = offset % width;
        int up = offset / width;
        return {rect[0] + across, rect[1] + up};
    }

private:
    vector<vector<int>> rects;
    vector<long long> totals;
    mt19937 rng;
};
