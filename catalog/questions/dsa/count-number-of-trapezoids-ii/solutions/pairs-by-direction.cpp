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
        // Segments grouped by middle (the ends added up), then by direction.
        map<pair<int, int>, map<pair<int, int>, long long>> mids;
        int n = points.size();
        for (int i = 0; i < n - 1; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            for (int j = i + 1; j < n; j++) {
                int x2 = points[j][0], y2 = points[j][1];
                int across = x2 - x1, up = y2 - y1;
                // Point every segment to the right, or straight up.
                if (across < 0 || (across == 0 && up < 0)) {
                    across = -across;
                    up = -up;
                }
                int g = gcd(abs(across), abs(up));
                pair<int, int> way = {across / g, up / g};
                // Every point on the line through (x1, y1) with this direction gives the same value here.
                long long line = (long long)way.second * x1 - (long long)way.first * y1;
                lines[way][line]++;
                pair<int, int> mid = {x1 + x2, y1 + y2};
                mids[mid][way]++;
            }
        }
        long long counted = 0;
        // Two segments with one direction on different lines are the parallel sides of a shape.
        for (auto& [direction, lineCounts] : lines) {
            long long segments = 0, sameLine = 0;
            for (auto& [line, k] : lineCounts) {
                segments += k;
                sameLine += k * k;
            }
            long long pairs = (segments * segments - sameLine) / 2;
            counted += pairs;
        }
        // Two segments that cross at one middle are a parallelogram's diagonals. It was counted twice.
        long long total = counted;
        for (auto& [middle, wayCounts] : mids) {
            long long crossing = 0, sameWay = 0;
            for (auto& [way, k] : wayCounts) {
                crossing += k;
                sameWay += k * k;
            }
            long long extra = (crossing * crossing - sameWay) / 2;
            total -= extra;
        }
        return total;
    }
};
