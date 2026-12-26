#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int lcsOfThree(string a, string b, string c) {
        int n = a.size(), m = b.size(), k = c.size();
        // prev[j][t]: the answer for the first i - 1 letters of a, the first j of b and the first t of c.
        // An empty beginning shares nothing, so row 0 and column 0 stay 0 in every layer.
        vector<vector<int>> prev(m + 1, vector<int>(k + 1, 0));
        for (int i = 1; i <= n; i++) {
            char x = a[i - 1];
            vector<vector<int>> cur(m + 1, vector<int>(k + 1, 0));
            for (int j = 1; j <= m; j++) {
                char y = b[j - 1];
                for (int t = 1; t <= k; t++) {
                    char z = c[t - 1];
                    bool same = x == y && y == z;
                    int shorter = prev[j - 1][t - 1];
                    int dropA = prev[j][t], dropB = cur[j - 1][t], dropC = cur[j][t - 1];
                    if (same) {
                        // All three end in the same letter: end the shared string with it.
                        cur[j][t] = shorter + 1;
                    } else {
                        // At least one newest letter goes unused, so drop the one that costs least.
                        cur[j][t] = max(dropA, max(dropB, dropC));
                    }
                }
            }
            prev = cur;
        }
        return prev[m][k];
    }
};
