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
        collect(mat, diagonals);
        order(diagonals);

        vector<vector<int>> result(m, vector<int>(n));
        for (int r = 0; r < m; ++r) {
            for (int c = 0; c < n; ++c) {
                int key = r - c;
                int value = diagonals[key].back();
                diagonals[key].pop_back();
                result[r][c] = value;
            }
        }

        return result;
    }

private:
    void collect(const vector<vector<int>>& mat, unordered_map<int, vector<int>>& groups) {
        int m = mat.size();
        int n = mat[0].size();
        for (int r = 0; r < m; ++r) {
            for (int c = 0; c < n; ++c) {
                int key = r - c;  // the same for every cell on one diagonal
                groups[key].push_back(mat[r][c]);
            }
        }
    }

    void order(unordered_map<int, vector<int>>& diagonals) {
        for (auto& entry : diagonals) {
            vector<int>& d = entry.second;
            sort(d.rbegin(), d.rend());  // largest first: the smallest is last, where pop_back() takes it
        }
    }
};
