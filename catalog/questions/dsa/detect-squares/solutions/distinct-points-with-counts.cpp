#include <cstdlib>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class DetectSquares {
    map<pair<int, int>, int> counts;

public:
    DetectSquares() {}

    void add(vector<int>& point) {
        counts[{point[0], point[1]}]++;
    }

    int count(vector<int>& point) {
        int x = point[0], y = point[1];
        long long ways = 0;
        for (const auto& entry : counts) {
            int px = entry.first.first, py = entry.first.second;
            if (px == x || abs(px - x) != abs(py - y)) continue;
            auto a = counts.find({px, y});
            auto b = counts.find({x, py});
            if (a == counts.end() || b == counts.end()) continue;
            ways += (long long)entry.second * a->second * b->second;
        }
        return (int)ways;
    }
};
