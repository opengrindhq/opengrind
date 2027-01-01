#include <algorithm>
#include <cmath>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bestCoordinate(vector<vector<int>>& towers, int radius) {
        // No tower reaches past its own spot plus the radius, so every point beyond that has quality 0.
        int lastX = 0, lastY = 0;
        for (const vector<int>& t : towers) {
            lastX = max(lastX, t[0] + radius);
            lastY = max(lastY, t[1] + radius);
        }
        vector<vector<int>> totals(lastX + 1, vector<int>(lastY + 1, 0));
        for (int x = 0; x <= lastX; x++) {
            for (int y = 0; y <= lastY; y++) {
                vector<int> signals;
                for (const vector<int>& t : towers) {
                    long long dx = x - t[0], dy = y - t[1];
                    long long d2 = dx * dx + dy * dy;
                    if (d2 <= (long long)radius * radius) {
                        signals.push_back((int)floor(t[2] / (1 + sqrt((double)d2))));
                    } else {
                        signals.push_back(0);
                    }
                }
                totals[x][y] = accumulate(signals.begin(), signals.end(), 0);
            }
        }

        // Read the grid by x, then y, so the first of several equal totals is the one kept.
        int bestQuality = -1;
        vector<int> best = {0, 0};
        for (int x = 0; x <= lastX; x++) {
            for (int y = 0; y <= lastY; y++) {
                if (totals[x][y] > bestQuality) {
                    bestQuality = totals[x][y];
                    best = {x, y};
                }
            }
        }
        return best;
    }
};
