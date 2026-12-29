#include <string>
#include <vector>
using namespace std;

class Solution {
    const long long MOD = 1000000007LL;

    // How many ways to go on from this empty cell until the path stops.
    long long walk(const vector<string>& grid, int row, int col) {
        int last = (int)grid.size() - 1;
        if (col == last) return 1;  // the rightmost column: the path stops here
        long long paths = 0;
        if (row > 0 && grid[row - 1][col] == '.') paths += walk(grid, row - 1, col);
        if (grid[row][col + 1] == '.') paths += walk(grid, row, col + 1);
        return paths % MOD;
    }

public:
    int countPaths(vector<string>& grid) {
        int n = grid.size();
        int last = n - 1;
        long long answer = 0;
        for (int start = 0; start < n; start++) {
            if (grid[last][start] == '.') answer = (answer + walk(grid, last, start)) % MOD;
        }
        return (int)answer;
    }
};
