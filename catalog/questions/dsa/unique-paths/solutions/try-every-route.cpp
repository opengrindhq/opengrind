#include <string>
using namespace std;

class Solution {
    int m = 0, n = 0;

    // How many routes run from this cell to the finish.
    int routes(int row, int col) {
        if (row == m - 1 && col == n - 1) return 1;  // the finish: one route, which stops here
        int total = 0;
        string move;
        if (row + 1 < m) {
            move = "down";
            total += routes(row + 1, col);
        }
        if (col + 1 < n) {
            move = "right";
            total += routes(row, col + 1);
        }
        return total;
    }

public:
    int uniquePaths(int m, int n) {
        this->m = m;
        this->n = n;
        int answer = routes(0, 0);  // the start's count is every route
        return answer;
    }
};
