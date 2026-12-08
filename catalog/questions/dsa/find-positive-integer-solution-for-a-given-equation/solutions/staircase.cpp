#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findSolution(CustomFunction& fn, int z) {
        vector<vector<int>> answers;
        int x = 1, y = 1000;
        while (x <= 1000 && y >= 1) {
            int value = fn.f(x, y);
            if (value < z) {
                x++;
            } else if (value > z) {
                y--;
            } else {
                answers.push_back({x, y});
                x++;
                y--;
            }
        }
        return answers;
    }
};
