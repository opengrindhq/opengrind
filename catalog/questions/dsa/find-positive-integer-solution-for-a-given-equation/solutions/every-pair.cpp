#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findSolution(CustomFunction& fn, int z) {
        vector<vector<int>> answers;
        for (int x = 1; x <= 1000; x++) {
            for (int y = 1; y <= 1000; y++) {
                if (fn.f(x, y) == z) answers.push_back({x, y});
            }
        }
        return answers;
    }
};
