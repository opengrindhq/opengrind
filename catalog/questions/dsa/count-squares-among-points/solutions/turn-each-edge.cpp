#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countSquares(vector<int>& xs, vector<int>& ys) {
        int n = xs.size();
        unordered_set<long long> points;
        for (int i = 0; i < n; i++) points.insert(key(xs[i], ys[i]));
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == j) continue;
                int dx = xs[j] - xs[i], dy = ys[j] - ys[i];
                // A quarter turn to the left makes the step (dx, dy) into (-dy, dx).
                int ax = xs[i] - dy, ay = ys[i] + dx;
                int bx = xs[j] - dy, by = ys[j] + dx;
                bool found = points.count(key(ax, ay)) && points.count(key(bx, by));
                if (found) count++;
            }
        }
        // Each square is found once for each of its four sides, walked in one direction.
        return count / 4;
    }

private:
    // One number for each place. A turned corner stays within 3000 of zero on both axes.
    long long key(int x, int y) {
        return (x + 5000LL) * 10000 + (y + 5000);
    }
};
