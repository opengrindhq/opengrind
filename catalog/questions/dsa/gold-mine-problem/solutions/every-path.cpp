#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // The most gold on a path from this cell to the last column.
    int go(const vector<vector<int>>& mine, int r, int c) {
        int n = mine.size(), m = mine[0].size();
        int here = mine[r][c];
        if (c == m - 1) return here;
        int ahead = 0;
        for (int nr = r - 1; nr <= r + 1; nr++) {
            if (nr >= 0 && nr < n) ahead = max(ahead, go(mine, nr, c + 1));
        }
        return here + ahead;
    }

public:
    int maxGold(vector<vector<int>>& mine) {
        int n = mine.size();
        int answer = 0;
        for (int r = 0; r < n; r++) answer = max(answer, go(mine, r, 0));
        return answer;
    }
};
