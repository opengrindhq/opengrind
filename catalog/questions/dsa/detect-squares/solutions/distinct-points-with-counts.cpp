#include <cstdlib>
#include <unordered_map>
#include <vector>
using namespace std;

class DetectSquares {
    // x * 1001 + y -> how many copies are stored; no coordinate passes 1000, so two points never share a key
    unordered_map<int, int> counts;

    static int key(int x, int y) {
        return x * 1001 + y;
    }

    int copiesAt(int x, int y) const {
        auto found = counts.find(key(x, y));
        return found == counts.end() ? 0 : found->second;
    }

public:
    DetectSquares() {}

    void add(vector<int>& point) {
        counts[key(point[0], point[1])]++;
    }

    int count(vector<int>& point) {
        int x = point[0], y = point[1];
        long long ways = 0;
        for (const auto& [stored, copies] : counts) {
            int px = stored / 1001, py = stored % 1001;
            int width = abs(px - x), height = abs(py - y);
            long long squares = 0;
            // Equal and above zero: this point can be the corner across from the query.
            if (width == height && width > 0) {
                // The other two corners have no choice left. A missing point has no copies.
                int onRow = copiesAt(px, y);
                int onColumn = copiesAt(x, py);
                squares = (long long)copies * onRow * onColumn;
            }
            ways += squares;
        }
        return (int)ways;
    }
};
