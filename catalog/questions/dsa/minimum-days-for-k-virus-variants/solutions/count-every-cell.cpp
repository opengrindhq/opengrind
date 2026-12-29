#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<vector<int>>& points, int k) {
        // The best cell is never outside the smallest box that holds every start.
        int left = points[0][0], right = left, bottom = points[0][1], top = bottom;
        for (auto& p : points) {
            left = min(left, p[0]);
            right = max(right, p[0]);
            bottom = min(bottom, p[1]);
            top = max(top, p[1]);
        }
        int days = -1, best = 0;
        while (best < k) {
            days++;
            vector<vector<char>> held;  // held[y - bottom][x - left] is how many variants cell (x, y) holds on this day
            for (int y = bottom; y <= top; y++) {
                vector<char> row(right - left + 1);
                for (int x = left; x <= right; x++) {
                    int count = 0;
                    for (auto& p : points)
                        if (abs(x - p[0]) + abs(y - p[1]) <= days) count++;
                    row[x - left] = count;
                    best = max(best, count);
                }
                held.push_back(row);
            }
        }
        return days;
    }
};
