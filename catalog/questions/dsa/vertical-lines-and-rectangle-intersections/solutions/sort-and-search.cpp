#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countIntersections(vector<int>& lines, vector<vector<int>>& rects) {
        vector<int> xs = lines;
        sort(xs.begin(), xs.end());
        long long total = 0;
        for (auto& r : rects) {
            // Lines on the left side are taken away, and lines on the right side are never counted.
            long long upToLeft = countUpTo(xs, r[0]);
            long long beforeRight = countBefore(xs, r[2]);
            long long inside = beforeRight - upToLeft;
            total += 2 * inside;
        }
        return total;
    }

private:
    // How many lines sit at side or left of it.
    static long long countUpTo(const vector<int>& xs, int side) {
        return upper_bound(xs.begin(), xs.end(), side) - xs.begin();
    }

    // How many lines sit strictly left of side.
    static long long countBefore(const vector<int>& xs, int side) {
        return lower_bound(xs.begin(), xs.end(), side) - xs.begin();
    }
};
