#include <vector>
#include <algorithm>
using namespace std;

class Solution {
    static constexpr int NONE = -10000;  // no path reaches the cell: so low that no cherries can lift it to zero

    // Most cherries on one right-or-down path from the top-left to the bottom-right, thorns blocked.
    // Below zero when every such path is blocked. best[c] is for the c-th cell of the row being filled, from 1.
    int bestReturn(const vector<vector<int>>& grid) {
        int n = grid.size();
        vector<int> best(n + 1, NONE);
        best[1] = 0;
        for (auto& row : grid)
            for (int c = 1; c <= n; c++)
                best[c] = row[c - 1] == -1 ? NONE : max(best[c], best[c - 1]) + row[c - 1];
        return best[n];
    }

    // Moves to the next choice of which moves go down. False when there is none left.
    bool nextChoice(vector<int>& downs, int moves) {
        int k = downs.size(), i = k - 1;
        while (i >= 0 && downs[i] == moves - k + i) i--;
        if (i < 0) return false;
        downs[i]++;
        for (int j = i + 1; j < k; j++) downs[j] = downs[j - 1] + 1;
        return true;
    }

public:
    int cherryPickup(vector<vector<int>>& grid) {
        int n = grid.size();
        int answer = 0;
        vector<int> downs(n - 1);
        for (int i = 0; i < n - 1; i++) downs[i] = i;
        do {
            int r = 0, c = 0, next = 0;
            vector<pair<int, int>> trip = {{0, 0}};
            for (int t = 0; t < 2 * n - 2; t++) {
                if (next < n - 1 && downs[next] == t) {
                    r++;
                    next++;
                } else {
                    c++;
                }
                trip.push_back({r, c});
            }
            bool blocked = false;
            for (auto& cell : trip) blocked = blocked || grid[cell.first][cell.second] == -1;
            if (blocked) continue;
            vector<vector<int>> after = grid;
            int picked = 0;
            for (auto& cell : trip) {
                picked += after[cell.first][cell.second];
                after[cell.first][cell.second] = 0;
            }
            int back = bestReturn(after);
            if (back >= 0) {
                int total = picked + back;
                answer = max(answer, total);
            }
        } while (nextChoice(downs, 2 * n - 2));
        return answer;
    }
};
