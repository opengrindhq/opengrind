#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPoints(vector<vector<int>>& points, vector<vector<int>>& queries) {
        vector<int> answers;
        for (const vector<int>& query : queries) {
            long long cx = query[0], cy = query[1], r = query[2];
            int inside = 0;
            for (const vector<int>& point : points) {
                long long dx = point[0] - cx, dy = point[1] - cy;
                if (dx * dx + dy * dy <= r * r) inside++;
            }
            answers.push_back(inside);
        }
        return answers;
    }
};
