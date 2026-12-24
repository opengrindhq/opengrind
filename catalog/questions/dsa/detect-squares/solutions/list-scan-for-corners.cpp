#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class DetectSquares {
    vector<pair<int, int>> points;  // every point added, copies included

public:
    DetectSquares() {}

    void add(vector<int>& point) {
        points.push_back({point[0], point[1]});
    }

    int count(vector<int>& point) {
        int x = point[0], y = point[1];
        long long ways = 0;
        for (auto [px, py] : points) {
            int width = abs(px - x), height = abs(py - y);
            long long squares = 0;
            if (width == height && width > 0) {
                // Count the copies of each of the two other corners by scanning the whole list.
                long long onRow = std::count(points.begin(), points.end(), make_pair(px, y));
                long long onColumn = std::count(points.begin(), points.end(), make_pair(x, py));
                squares = onRow * onColumn;
            }
            ways += squares;
        }
        return (int)ways;
    }
};
