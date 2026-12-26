#include <vector>
using namespace std;

class SubrectangleQueries {
public:
    SubrectangleQueries(vector<vector<int>>& rectangle) : grid(rectangle) {}

    void updateSubrectangle(int row1, int col1, int row2, int col2, int newValue) {
        for (int r = row1; r <= row2; r++) {
            for (int c = col1; c <= col2; c++) grid[r][c] = newValue;
        }
    }

    int getValue(int row, int col) {
        return grid[row][col];
    }

private:
    vector<vector<int>> grid;
};
