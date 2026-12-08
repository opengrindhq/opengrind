#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> kroneckerProduct(vector<vector<int>>& a, vector<vector<int>>& b) {
        int n = a.size(), m = a[0].size();
        int p = b.size(), q = b[0].size();
        vector<vector<int>> c(n * p, vector<int>(m * q, 0));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                for (int k = 0; k < p; k++)
                    for (int l = 0; l < q; l++)
                        c[i * p + k][j * q + l] = a[i][j] * b[k][l];
        return c;
    }
};
