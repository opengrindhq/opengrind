#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> circleIntersections(vector<vector<int>>& cases) {
        vector<string> out;
        for (const auto& c : cases) {
            long long dx = llabs((long long)c[0] - c[2]);
            long long dy = llabs((long long)c[1] - c[3]);
            long long d2 = dx * dx + dy * dy;
            long long down = wholeRoot(d2, dx + dy);
            long long up = down * down == d2 ? down : down + 1;
            long long nearest = llabs((long long)c[4] - c[5]);
            long long farthest = (long long)c[4] + c[5];
            string answer = nearest <= down && up <= farthest ? "YES" : "NO";
            out.push_back(answer);
        }
        return out;
    }

private:
    // The largest whole number whose square is at most `square`. It is never above `high`.
    long long wholeRoot(long long square, long long high) {
        long long low = 0;
        while (low < high) {
            long long mid = (low + high + 1) / 2;
            if (mid <= square / mid) low = mid;
            else high = mid - 1;
        }
        return low;
    }
};
