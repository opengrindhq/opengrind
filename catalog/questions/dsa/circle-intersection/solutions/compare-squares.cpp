#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> circleIntersections(vector<vector<int>>& cases) {
        vector<string> out;
        for (const auto& c : cases) {
            long long dx = (long long)c[2] - c[0];
            long long dy = (long long)c[3] - c[1];
            long long d2 = dx * dx + dy * dy;
            long long nearest = (long long)c[4] - c[5];
            long long farthest = (long long)c[4] + c[5];
            long long nearest2 = nearest * nearest;
            long long farthest2 = farthest * farthest;
            string answer = nearest2 <= d2 && d2 <= farthest2 ? "YES" : "NO";
            out.push_back(answer);
        }
        return out;
    }
};
