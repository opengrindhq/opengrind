#include <vector>
using namespace std;

class Solution {
public:
    int digitCubeTotal(vector<vector<int>>& matrix) {
        int total = 0;
        bool found = false;
        for (int i = 0; i < (int)matrix.size(); i++) {
            for (int j = 0; j < (int)matrix[i].size(); j++) {
                int value = matrix[i][j];
                long long cubes = 0;
                for (int rest = value; rest > 0; rest /= 10) {
                    int digit = rest % 10;
                    int cube = digit * digit * digit;
                    cubes += cube;
                }
                if (cubes == value) {
                    int added = i * i + j * j;
                    total += added;
                    found = true;
                }
            }
        }
        return found ? total : -1;
    }
};
