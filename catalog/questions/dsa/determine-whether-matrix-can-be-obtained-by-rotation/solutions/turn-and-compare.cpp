#include <vector>
using namespace std;

class Solution {
public:
    bool findRotation(vector<vector<int>>& mat, vector<vector<int>>& target) {
        int n = mat.size();
        vector<vector<int>> current = mat;
        for (int turn = 0; turn < 4; turn++) {
            if (current == target) return true;
            vector<vector<int>> next(n, vector<int>(n));
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    next[i][j] = current[n - 1 - j][i];
                }
            }
            current = next;
        }
        return false;
    }
};
