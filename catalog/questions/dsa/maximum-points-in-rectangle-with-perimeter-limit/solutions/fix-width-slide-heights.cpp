#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPoints(vector<int>& xs, vector<int>& ys, int perimeter) {
        int half = perimeter / 2;  // width + height may use this much
        vector<pair<int, int>> points;
        for (size_t k = 0; k < xs.size(); k++) points.push_back({xs[k], ys[k]});
        // Lowest point first.
        sort(points.begin(), points.end(),
             [](const pair<int, int>& a, const pair<int, int>& b) { return a.second < b.second; });
        vector<int> columns(xs);
        sort(columns.begin(), columns.end());
        columns.erase(unique(columns.begin(), columns.end()), columns.end());
        int best = 0;
        for (size_t i = 0; i < columns.size(); i++) {
            int left = columns[i];
            for (size_t j = i; j < columns.size(); j++) {
                int right = columns[j];
                int width = right - left;
                int room = half - width;  // what is left for the height
                if (room < 0) break;      // sides further right are wider still
                vector<int> band;
                for (auto& p : points)
                    if (left <= p.first && p.first <= right) band.push_back(p.second);
                int low = 0;
                for (int high = 0; high < (int)band.size(); high++) {
                    while (band[high] - band[low] > room) low++;
                    int count = high - low + 1;
                    best = max(best, count);
                }
            }
        }
        return best;
    }
};
