#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bestCoordinate(vector<vector<int>>& towers, int radius) {
        // A point outside the 0 to 50 box can be moved toward it and never lose a tower or any signal.
        int bestQuality = -1;
        vector<int> best = {0, 0};
        for (int x = 0; x <= 50; x++) {
            for (int y = 0; y <= 50; y++) {
                int quality = 0;
                for (const vector<int>& t : towers) {
                    long long dx = x - t[0], dy = y - t[1];
                    long long d2 = dx * dx + dy * dy;
                    if (d2 <= (long long)radius * radius) {
                        quality += (int)floor(t[2] / (1 + sqrt((double)d2)));
                    }
                }
                if (quality > bestQuality) {
                    bestQuality = quality;
                    best = {x, y};
                }
            }
        }
        return best;
    }
};
