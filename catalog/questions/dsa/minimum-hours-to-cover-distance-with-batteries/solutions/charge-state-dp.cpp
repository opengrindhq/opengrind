#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minHours(int distance, int battery) {
        const int INF = 1000000000;
        int m = distance;
        // layer[r][c]: least total drop so far, with a walking run of r and c charges made.
        vector<vector<int>> layer(m + 1, vector<int>(m + 1, INF));
        layer[0][0] = 0;
        for (int step = 0; step < m; step++) {
            // A charge ends the run: move each state to run 0 with one more charge.
            for (int c = 0; c < m; c++) {
                int best = INF;
                for (int r = 0; r <= m; r++) best = min(best, layer[r][c]);
                layer[0][c + 1] = min(layer[0][c + 1], best);
            }
            vector<vector<int>> nxt(m + 1, vector<int>(m + 1, INF));
            for (int r = 0; r <= m; r++)
                for (int c = 0; c <= m; c++) {
                    int s = layer[r][c];
                    // The next walk drops the battery by r; the battery must stay at 0 or more.
                    if (s < INF && battery + c - s >= r)
                        nxt[r + 1][c] = min(nxt[r + 1][c], s + r);
                }
            layer = nxt;
        }
        int fewest = INF;
        for (int r = 0; r <= m; r++)
            for (int c = 0; c <= m; c++)
                if (layer[r][c] < INF) fewest = min(fewest, c);
        return m + fewest;
    }
};
