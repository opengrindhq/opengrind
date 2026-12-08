#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> circleIntersections(vector<vector<int>>& cases) {
        vector<string> out;
        for (const auto& c : cases) {
            long long dx = (long long)c[0] - c[2];
            long long dy = (long long)c[1] - c[3];
            long long d2 = dx * dx + dy * dy;
            long long sum = (long long)c[4] + c[5];
            long long diff = (long long)c[4] - c[5];
            out.push_back(diff * diff <= d2 && d2 <= sum * sum ? "YES" : "NO");
        }
        return out;
    }
};
