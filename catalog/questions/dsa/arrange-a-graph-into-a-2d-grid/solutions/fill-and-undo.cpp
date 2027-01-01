#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> constructGridLayout(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Only one size, and the same size turned on its side, has this many touching pairs.
        int cols = 1;
        while (cols < n && (n % cols != 0 || 2 * n - cols - n / cols != (int)edges.size())) cols++;
        int rows = n / cols;

        vector<vector<int>> grid(rows, vector<int>(cols, -1));
        vector<bool> used(n, false);
        vector<deque<int>> options;  // for each cell reached: the nodes still to try there
        int cell = 0;
        while (0 <= cell && cell < n) {
            int row = cell / cols, col = cell % cols;
            int above = row > 0 ? grid[row - 1][col] : -1;
            int left = col > 0 ? grid[row][col - 1] : -1;
            if ((int)options.size() == cell) {
                // First time here: keep the unused nodes joined to both cells already filled beside it.
                deque<int> fits;
                if (cell == 0) {
                    for (int v = 0; v < n; v++) fits.push_back(v);
                } else {
                    for (int v : adj[above >= 0 ? above : left]) {
                        bool joined = left < 0 || find(adj[v].begin(), adj[v].end(), left) != adj[v].end();
                        if (!used[v] && joined) fits.push_back(v);
                    }
                }
                options.push_back(fits);
            } else {
                // Back here: the node in this cell led nowhere, so take it out.
                used[grid[row][col]] = false;
                grid[row][col] = -1;
            }
            if (!options[cell].empty()) {
                int node = options[cell].front();
                options[cell].pop_front();
                grid[row][col] = node;
                used[node] = true;
                cell++;
            } else {
                options.pop_back();
                cell--;
            }
        }
        return grid;
    }
};
