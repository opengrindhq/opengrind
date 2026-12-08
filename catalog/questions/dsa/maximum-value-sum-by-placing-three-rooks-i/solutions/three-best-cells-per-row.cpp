#include <algorithm>
#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumValueSum(vector<vector<int>>& board) {
        int rows = (int)board.size(), cols = (int)board[0].size();
        // Each row keeps its three best cells as (value, column), best first.
        vector<vector<pair<long long, int>>> top(rows);
        for (int r = 0; r < rows; r++) {
            vector<int> order(cols);
            iota(order.begin(), order.end(), 0);
            partial_sort(order.begin(), order.begin() + 3, order.end(),
                         [&](int a, int b) { return board[r][a] > board[r][b]; });
            for (int t = 0; t < 3; t++) top[r].push_back({board[r][order[t]], order[t]});
        }
        // Rows are sorted by their best cell, so the bound below only shrinks as the search goes on.
        sort(top.begin(), top.end(), [](const vector<pair<long long, int>>& a, const vector<pair<long long, int>>& b) {
            return a[0].first > b[0].first;
        });
        bool found = false;
        long long best = 0;
        for (int i = 0; i + 2 < rows; i++) {
            if (found && top[i][0].first + top[i + 1][0].first + top[i + 2][0].first <= best) break;
            for (int j = i + 1; j + 1 < rows; j++) {
                if (found && top[i][0].first + top[j][0].first + top[j + 1][0].first <= best) break;
                for (int k = j + 1; k < rows; k++) {
                    if (found && top[i][0].first + top[j][0].first + top[k][0].first <= best) break;
                    for (const auto& a : top[i]) {
                        for (const auto& b : top[j]) {
                            if (b.second == a.second) continue;
                            for (const auto& c : top[k]) {
                                if (c.second == a.second || c.second == b.second) continue;
                                long long total = a.first + b.first + c.first;
                                if (!found || total > best) {
                                    best = total;
                                    found = true;
                                }
                            }
                        }
                    }
                }
            }
        }
        return best;
    }
};
