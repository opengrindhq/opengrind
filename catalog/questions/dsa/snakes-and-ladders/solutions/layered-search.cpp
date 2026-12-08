#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int snakesAndLadders(vector<vector<int>>& board) {
        int n = board.size();
        int target = n * n;
        auto destination = [&](int square) {
            int row = (square - 1) / n;
            int col = (square - 1) % n;
            if (row % 2 == 1) col = n - 1 - col;
            int value = board[n - 1 - row][col];
            return value == -1 ? square : value;
        };
        vector<int> dist(target + 1, -1);
        dist[1] = 0;
        vector<int> order{1};
        for (size_t head = 0; head < order.size(); head++) {
            int cur = order[head];
            if (cur == target) return dist[cur];
            for (int nxt = cur + 1; nxt <= min(cur + 6, target); nxt++) {
                int after = destination(nxt);
                if (dist[after] == -1) {
                    dist[after] = dist[cur] + 1;
                    order.push_back(after);
                }
            }
        }
        return -1;
    }
};
