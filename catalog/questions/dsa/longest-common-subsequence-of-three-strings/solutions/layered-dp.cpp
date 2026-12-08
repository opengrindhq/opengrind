#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lcsOfThree(string a, string b, string c) {
        int n = a.size(), m = b.size(), k = c.size();
        vector<vector<int>> prev(m + 1, vector<int>(k + 1, 0));
        for (int i = 1; i <= n; i++) {
            vector<vector<int>> cur(m + 1, vector<int>(k + 1, 0));
            for (int j = 1; j <= m; j++)
                for (int t = 1; t <= k; t++) {
                    if (a[i - 1] == b[j - 1] && b[j - 1] == c[t - 1])
                        cur[j][t] = prev[j - 1][t - 1] + 1;
                    else
                        cur[j][t] = max(prev[j][t], max(cur[j - 1][t], cur[j][t - 1]));
                }
            prev = cur;
        }
        return prev[m][k];
    }
};
