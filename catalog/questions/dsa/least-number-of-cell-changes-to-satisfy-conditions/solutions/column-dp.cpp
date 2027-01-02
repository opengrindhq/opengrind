#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        // changes[j][v]: how many cells of column j must change to make it all v.
        vector<vector<int>> changes(cols, vector<int>(10, rows));
        for (auto& row : grid) {
            for (int col = 0; col < cols; col++) changes[col][row[col]]--;
        }
        // best[v]: fewest changes for the columns so far, when the latest column is all v.
        vector<int> best = changes[0];
        for (int j = 1; j < cols; j++) {
            vector<int> order(10);
            for (int v = 0; v < 10; v++) order[v] = v;
            sort(order.begin(), order.end(), [&](int a, int b) { return best[a] < best[b]; });
            int cheapest = order[0], runnerUp = order[1];
            vector<int> next(10);
            for (int v = 0; v < 10; v++) {
                int other = v == cheapest ? runnerUp : cheapest;
                next[v] = changes[j][v] + best[other];
            }
            best = next;
        }
        int last = min_element(best.begin(), best.end()) - best.begin();
        return best[last];
    }
};
