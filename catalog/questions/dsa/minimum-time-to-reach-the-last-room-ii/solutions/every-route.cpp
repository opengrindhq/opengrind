#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    int rows, cols;
    vector<vector<bool>> onRoute;

    // The earliest second in the last room, from room (r, c) at second time, when the next step costs step.
    long long walk(vector<vector<int>>& moveTime, int r, int c, long long time, int step) {
        bool atEnd = r == rows - 1 && c == cols - 1;
        if (atEnd) return time;
        onRoute[r][c] = true;
        long long earliest = LLONG_MAX;
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || onRoute[nr][nc]) continue;
            long long start = max(time, (long long)moveTime[nr][nc]);  // wait for the room to open
            earliest = min(earliest, walk(moveTime, nr, nc, start + step, 3 - step));
        }
        onRoute[r][c] = false;
        return earliest;
    }

public:
    int minTimeToReach(vector<vector<int>>& moveTime) {
        rows = moveTime.size();
        cols = moveTime[0].size();
        onRoute.assign(rows, vector<bool>(cols, false));
        return (int)walk(moveTime, 0, 0, 0, 1);
    }
};
