#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    int n = 0;
    long long best = 0;
    vector<int> group;

    // Add rectangle j to the group: the shared part can only get smaller.
    void visit(vector<vector<int>>& bottomLeft, vector<vector<int>>& topRight, int j, int left, int bottom, int right, int top) {
        group.push_back(j);
        left = max(left, bottomLeft[j][0]);
        bottom = max(bottom, bottomLeft[j][1]);
        right = min(right, topRight[j][0]);
        top = min(top, topRight[j][1]);
        int width = right - left;
        int height = top - bottom;
        long long side = min(width, height);
        if (group.size() >= 2) {
            long long area = side > 0 ? side * side : 0;
            best = max(best, area);
        }
        if (side > 0) {
            for (int k = j + 1; k < n; k++) {
                visit(bottomLeft, topRight, k, left, bottom, right, top);
            }
        }
        group.pop_back();
    }

public:
    long long largestSquareArea(vector<vector<int>>& bottomLeft, vector<vector<int>>& topRight) {
        n = bottomLeft.size();
        best = 0;
        group.clear();
        for (int first = 0; first < n; first++) {
            visit(bottomLeft, topRight, first, bottomLeft[first][0], bottomLeft[first][1], topRight[first][0], topRight[first][1]);
        }
        return best;
    }
};
