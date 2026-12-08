#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> multiply(vector<vector<int>>& mat1, vector<vector<int>>& mat2) {
        int m = mat1.size(), k = mat1[0].size(), n = mat2[0].size();
        vector<vector<pair<int, int>>> nonzero(k);
        for (int x = 0; x < k; x++) {
            for (int j = 0; j < n; j++) {
                if (mat2[x][j] != 0) nonzero[x].push_back({j, mat2[x][j]});
            }
        }

        vector<vector<int>> res(m, vector<int>(n, 0));
        for (int i = 0; i < m; i++) {
            for (int x = 0; x < k; x++) {
                int a = mat1[i][x];
                if (a == 0) continue;
                for (auto [j, b] : nonzero[x]) {
                    res[i][j] += a * b;
                }
            }
        }
        return res;
    }
};
