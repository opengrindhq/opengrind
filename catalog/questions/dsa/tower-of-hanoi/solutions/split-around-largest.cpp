#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> hanoiMoves(int n) {
        vector<vector<int>> moves;
        solve(n, 1, 3, 2, moves);
        return moves;
    }

private:
    void solve(int k, int src, int dst, int spare, vector<vector<int>>& moves) {
        if (k == 0) return;
        solve(k - 1, src, spare, dst, moves);
        moves.push_back({src, dst});
        solve(k - 1, spare, dst, src, moves);
    }
};
