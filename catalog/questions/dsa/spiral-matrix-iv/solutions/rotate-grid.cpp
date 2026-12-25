#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> spiralMatrix(int m, int n, ListNode* head) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        vector<vector<int>> grid(m, vector<int>(n, -1));
        // Each cell is a (row, col) pair. Take the top row, then turn what is left a quarter turn
        // anticlockwise so its right side becomes the new top, and repeat.
        vector<vector<pair<int, int>>> rest(m);
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) rest[r].push_back({r, c});
        }
        vector<pair<int, int>> order;
        while (!rest.empty()) {
            vector<pair<int, int>> topRow = rest[0];
            order.insert(order.end(), topRow.begin(), topRow.end());
            vector<vector<pair<int, int>>> turned;
            if (rest.size() > 1) {
                for (int c = (int)topRow.size() - 1; c >= 0; c--) {
                    vector<pair<int, int>> row;
                    for (size_t r = 1; r < rest.size(); r++) row.push_back(rest[r][c]);
                    turned.push_back(row);
                }
            }
            rest = turned;
        }
        for (size_t k = 0; k < values.size() && k < order.size(); k++) {
            grid[order[k].first][order[k].second] = values[k];
        }
        return grid;
    }
};
