#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int finalPositionOfSnake(int n, vector<string>& commands) {
        int row = 0, col = 0;
        for (const string& command : commands) {
            if (command == "UP") row--;
            else if (command == "DOWN") row++;
            else if (command == "LEFT") col--;
            else col++;
        }
        return row * n + col;
    }
};
