#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int snakesAndLadders(vector<vector<int>>& board) {
        int n = board.size();
        int target = n * n;
        auto destination = [&](int square) {
            int row = (square - 1) / n;  // row counts up from the bottom
            int col = (square - 1) % n;
            if (row % 2 == 1) col = n - 1 - col;  // every second row runs right to left
            int fromTop = n - 1 - row;
            int value = board[fromTop][col];
            return value == -1 ? square : value;
        };
        vector<int> dist(target + 1, -1);
        dist[1] = 0;
        vector<int> order{1};
        for (size_t head = 0; head < order.size(); head++) {
            int cur = order[head];
            if (cur == target) return dist[cur];
            int rolls = dist[cur] + 1;
            int reach = min(cur + 6, target);
            for (int nxt = cur + 1; nxt <= reach; nxt++) {
                int after = destination(nxt);  // at most one snake or ladder per roll
                if (dist[after] == -1) {
                    dist[after] = rolls;
                    order.push_back(after);
                }
            }
        }
        return -1;
    }
};
