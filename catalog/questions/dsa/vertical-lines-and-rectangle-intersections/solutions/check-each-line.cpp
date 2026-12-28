#include <vector>
using namespace std;

class Solution {
public:
    long long countIntersections(vector<int>& lines, vector<vector<int>>& rects) {
        long long total = 0;
        for (auto& r : rects) {
            int x1 = r[0], x2 = r[2];
            for (int x : lines) {
                // A line on a side doesn't cross, so both comparisons are strict.
                if (x1 < x && x < x2) total += 2;
            }
        }
        return total;
    }
};
