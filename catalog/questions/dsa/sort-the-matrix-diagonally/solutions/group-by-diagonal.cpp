#include <algorithm>
#include <unordered_map>
#include <vector>

using namespace std;

class Solution {
public:
    vector<vector<int>> diagonalSort(vector<vector<int>>& mat) {
        int m = mat.size();
        int n = mat[0].size();
        unordered_map<int, vector<int>> diagonals;

        for (int r = 0; r < m; ++r) {
            for (int c = 0; c < n; ++c) {
                diagonals[r - c].push_back(mat[r][c]);
            }
        }

        for (auto& entry : diagonals) {
            sort(entry.second.rbegin(), entry.second.rend());
        }

        vector<vector<int>> result = mat;
        for (int r = 0; r < m; ++r) {
            for (int c = 0; c < n; ++c) {
                result[r][c] = diagonals[r - c].back();
                diagonals[r - c].pop_back();
            }
        }

        return result;
    }
};
