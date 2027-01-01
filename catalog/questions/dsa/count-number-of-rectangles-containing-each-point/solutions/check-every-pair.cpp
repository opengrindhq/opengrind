#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countRectangles(vector<vector<int>>& rectangles, vector<vector<int>>& points) {
        vector<int> result;
        for (auto& point : points) {
            int x = point[0], y = point[1];
            int count = 0;
            for (auto& rectangle : rectangles) {
                int length = rectangle[0], height = rectangle[1];
                if (x <= length && y <= height) count++;
            }
            result.push_back(count);
        }
        return result;
    }
};
