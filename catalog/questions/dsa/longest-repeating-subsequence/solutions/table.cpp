#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestRepeatingSubsequence(string text) {
        int n = text.size();
        vector<vector<int>> best(n + 1, vector<int>(n + 1, 0));
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= n; j++) {
                if (i != j && text[i - 1] == text[j - 1]) {
                    best[i][j] = best[i - 1][j - 1] + 1;
                } else {
                    best[i][j] = max(best[i - 1][j], best[i][j - 1]);
                }
            }
        }
        return best[n][n];
    }
};
