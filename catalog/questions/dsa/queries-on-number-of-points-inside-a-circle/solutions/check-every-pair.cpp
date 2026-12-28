#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPoints(vector<vector<int>>& points, vector<vector<int>>& queries) {
        vector<int> answers;
        for (const vector<int>& query : queries) {
            int cx = query[0], cy = query[1], r = query[2];
            int limit = r * r;
            int inside = 0;
            for (const vector<int>& point : points) {
                int dx = point[0] - cx;
                int dy = point[1] - cy;
                int squared = dx * dx + dy * dy;
                if (squared <= limit) inside++;
            }
            answers.push_back(inside);
        }
        return answers;
    }
};
