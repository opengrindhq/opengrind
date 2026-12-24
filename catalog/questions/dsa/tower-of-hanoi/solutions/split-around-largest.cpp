#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> hanoiMoves(int n) {
        rods.assign(4, {}); // each rod from bottom to top; there is no rod 0
        for (int disk = n; disk > 0; disk--) rods[1].push_back(disk);
        moves.clear();
        solve(n, 1, 3, 2);
        return moves;
    }

private:
    vector<vector<int>> rods;
    vector<vector<int>> moves;

    void move(int src, int dst) {
        rods[dst].push_back(rods[src].back());
        rods[src].pop_back();
        moves.push_back({src, dst});
    }

    // Move the k smallest disks from src to dst.
    void solve(int k, int src, int dst, int spare) {
        if (k == 0) return;
        solve(k - 1, src, spare, dst); // clear the smaller disks off disk k, onto the spare rod
        move(src, dst); // disk k is on top now, and dst holds nothing smaller
        solve(k - 1, spare, dst, src); // put the smaller disks back on top of disk k
    }
};
