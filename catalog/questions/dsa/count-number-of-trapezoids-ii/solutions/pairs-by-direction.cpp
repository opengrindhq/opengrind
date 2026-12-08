#include <map>
#include <numeric>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long countTrapezoids(vector<vector<int>>& points) {
        // Segments grouped by direction, then by the line they sit on.
        map<pair<int, int>, map<long long, long long>> lines;
        // Segments grouped by midpoint (sum of endpoints), then by direction.
        map<pair<int, int>, map<pair<int, int>, long long>> mids;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int dx = points[j][0] - points[i][0];
                int dy = points[j][1] - points[i][1];
                if (dx < 0 || (dx == 0 && dy < 0)) {
                    dx = -dx;
                    dy = -dy;
                }
                int g = gcd(abs(dx), abs(dy));
                dx /= g;
                dy /= g;
                long long c = (long long)dy * points[i][0] - (long long)dx * points[i][1];
                pair<int, int> dir = {dx, dy};
                lines[dir][c]++;
                mids[{points[i][0] + points[j][0], points[i][1] + points[j][1]}][dir]++;
            }
        }
        long long total = 0;
        for (auto& entry : lines) {
            long long t = 0, same = 0;
            for (auto& line : entry.second) {
                t += line.second;
                same += line.second * line.second;
            }
            total += (t * t - same) / 2;
        }
        for (auto& entry : mids) {
            long long t = 0, same = 0;
            for (auto& d : entry.second) {
                t += d.second;
                same += d.second * d.second;
            }
            total -= (t * t - same) / 2;
        }
        return total;
    }
};
