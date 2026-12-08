#include <vector>
#include <utility>
using namespace std;

class Solution {
public:
    int firstCompleteIndex(vector<int>& arr, vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        vector<pair<int, int>> where(m * n + 1);
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                where[mat[r][c]] = {r, c};
        vector<int> rowLeft(m, n), colLeft(n, m);
        for (int step = 0; step < (int)arr.size(); step++) {
            auto [r, c] = where[arr[step]];
            rowLeft[r]--;
            colLeft[c]--;
            if (rowLeft[r] == 0 || colLeft[c] == 0) return step;
        }
        return -1;
    }
};
