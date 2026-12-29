#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minLines(vector<vector<int>>& points) {
        int n = points.size();
        if (n == 1) return 1;
        full = (1 << n) - 1;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int x1 = points[i][0], y1 = points[i][1], x2 = points[j][0], y2 = points[j][1];
                int line = 0;
                for (int k = 0; k < n; k++) {
                    int x = points[k][0], y = points[k][1];
                    if ((x2 - x1) * (y - y1) == (y2 - y1) * (x - x1)) line |= 1 << k;
                }
                if (find(lines.begin(), lines.end(), line) == lines.end()) lines.push_back(line);
            }
        }
        int size = 1;
        vector<int> group;
        while (!coversAll(0, size, group)) size++;
        return size;
    }

private:
    int full = 0;
    // every different line through two or more points, as the points on it, one bit for each
    vector<int> lines;

    // Is there a group with `left` more lines, taken from start onward, that misses no point?
    bool coversAll(int start, int left, vector<int>& group) {
        if (left == 0) {
            int covered = 0;
            for (int g : group) covered |= lines[g];
            int missed = full & ~covered;
            return missed == 0;
        }
        for (int g = start; g < (int) lines.size(); g++) {
            group.push_back(g);
            if (coversAll(g + 1, left - 1, group)) return true;
            group.pop_back();
        }
        return false;
    }
};
