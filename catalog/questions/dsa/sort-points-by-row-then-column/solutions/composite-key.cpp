#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> sortPoints(vector<vector<int>>& points) {
        sort(points.begin(), points.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[1] != b[1] ? a[1] < b[1] : a[0] < b[0];
        });
        return points;
    }
};
