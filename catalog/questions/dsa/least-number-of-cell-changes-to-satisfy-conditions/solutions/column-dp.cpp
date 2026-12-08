#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> counts(cols, vector<int>(10, 0));
        for (auto& row : grid) {
            for (int j = 0; j < cols; j++) counts[j][row[j]]++;
        }
        vector<int> best(10);
        for (int v = 0; v < 10; v++) best[v] = rows - counts[0][v];
        for (int j = 1; j < cols; j++) {
            vector<int> order(10);
            for (int v = 0; v < 10; v++) order[v] = v;
            sort(order.begin(), order.end(), [&](int a, int b) { return best[a] < best[b]; });
            int cheapest = order[0], runnerUp = order[1];
            vector<int> next(10);
            for (int v = 0; v < 10; v++) {
                int other = v == cheapest ? runnerUp : cheapest;
                next[v] = rows - counts[j][v] + best[other];
            }
            best = next;
        }
        return *min_element(best.begin(), best.end());
    }
};
