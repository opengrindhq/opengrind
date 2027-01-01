#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    int rows, cols;
    vector<vector<bool>> onRoute;

    // The earliest second in the last room, from room (i, j) at second now.
    long long walk(vector<vector<int>>& moveTime, int i, int j, long long now) {
        bool atEnd = i == rows - 1 && j == cols - 1;
        if (atEnd) return now;
        onRoute[i][j] = true;
        long long earliest = LLONG_MAX;
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int x = i + dr[d], y = j + dc[d];
            if (x < 0 || x >= rows || y < 0 || y >= cols || onRoute[x][y]) continue;
            long long start = max(now, (long long)moveTime[x][y]);  // wait for the room to open
            earliest = min(earliest, walk(moveTime, x, y, start + 1));
        }
        onRoute[i][j] = false;
        return earliest;
    }

public:
    int minTimeToReach(vector<vector<int>>& moveTime) {
        rows = moveTime.size();
        cols = moveTime[0].size();
        onRoute.assign(rows, vector<bool>(cols, false));
        return (int)walk(moveTime, 0, 0, 0);
    }
};
