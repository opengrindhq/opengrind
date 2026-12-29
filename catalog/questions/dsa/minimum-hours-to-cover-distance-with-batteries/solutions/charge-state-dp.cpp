#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minHours(int distance, int battery) {
        const int INF = 1000000000;
        int m = distance;
        // Every charge adds one unit, so c charges leave budget[c] units to spend in all.
        vector<int> budget(m + 1);
        for (int c = 0; c <= m; c++) budget[c] = battery + c;
        // layer[r][c]: least total drop so far, when the current run has r walks and c charges were made.
        vector<vector<int>> layer(m + 1, vector<int>(m + 1, INF));
        layer[0][0] = 0;
        for (int mile = 1; mile <= m; mile++) {
            // A charge ends the run: the least drop of each column goes to run 0, one column on.
            vector<int> rested = layer[0];
            for (int c = 0; c < m; c++) {
                int least = INF;
                for (int r = 0; r <= m; r++) least = min(least, layer[r][c]);
                rested[c + 1] = min({rested[c + 1], rested[c], least});
            }
            layer[0] = rested;
            // Walk the mile: a run of r drops the battery by r, and becomes a run of r + 1.
            vector<vector<int>> nxt(m + 1, vector<int>(m + 1, INF));
            for (int r = 0; r < m; r++) {
                for (int c = 0; c <= m; c++) {
                    int total = layer[r][c] + r;
                    if (total <= budget[c]) nxt[r + 1][c] = total;
                }
            }
            layer = nxt;
        }
        int fewest = m;
        for (int r = 0; r <= m; r++) {
            for (int c = 0; c <= m; c++) {
                if (layer[r][c] < INF) fewest = min(fewest, c);
            }
        }
        return m + fewest;
    }
};
