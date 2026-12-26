#include <vector>
using namespace std;

class Solution {
public:
    bool findRotation(vector<vector<int>>& mat, vector<vector<int>>& target) {
        int n = mat.size();
        vector<vector<int>> current = mat;
        for (int turn = 0; turn < 4; turn++) {
            if (current == target) return true;
            vector<vector<int>> turned(n, vector<int>(n));
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    // Row i of the turned grid is column i of the old one, read from the bottom up.
                    int source = n - 1 - j;
                    turned[i][j] = current[source][i];
                }
            }
            current = turned;
        }
        return false;
    }
};
