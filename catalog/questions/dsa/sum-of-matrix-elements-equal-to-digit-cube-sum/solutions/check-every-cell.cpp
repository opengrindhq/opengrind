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
                for (int t = value; t > 0; t /= 10) {
                    int d = t % 10;
                    cubes += d * d * d;
                }
                if (cubes == value) {
                    total += i * i + j * j;
                    found = true;
                }
            }
        }
        return found ? total : -1;
    }
};
