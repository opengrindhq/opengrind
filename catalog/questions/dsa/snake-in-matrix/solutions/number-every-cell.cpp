#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int finalPositionOfSnake(int n, vector<string>& commands) {
        vector<vector<int>> cells(n, vector<int>(n));
        int number = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) cells[r][c] = number++;
        }
        int row = 0, col = 0;
        for (const string& command : commands) {
            if (command == "UP") row--;
            else if (command == "DOWN") row++;
            else if (command == "LEFT") col--;
            else col++;
        }
        return cells[row][col];
    }
};
