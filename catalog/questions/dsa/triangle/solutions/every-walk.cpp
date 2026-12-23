#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // The smallest total from this number down to the bottom row.
    int walk(const vector<vector<int>>& triangle, int row, int col) {
        if (row == (int)triangle.size()) return 0;  // past the bottom row: nothing left to add
        int number = triangle[row][col];
        int below = walk(triangle, row + 1, col);
        int right = walk(triangle, row + 1, col + 1);
        int smaller = min(below, right);
        int total = number + smaller;
        return total;
    }

public:
    int minimumTotal(vector<vector<int>>& triangle) {
        int answer = walk(triangle, 0, 0);
        return answer;
    }
};
