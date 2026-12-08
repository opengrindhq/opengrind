#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minDistance(string word1, string word2) {
        int n = word1.size(), m = word2.size();
        // steps[i][j]: deletions needed to make word1 from i and word2 from j equal.
        vector<vector<int>> steps(n + 1, vector<int>(m + 1, 0));
        for (int i = n; i >= 0; i--) {
            for (int j = m; j >= 0; j--) {
                if (i == n) steps[i][j] = m - j;
                else if (j == m) steps[i][j] = n - i;
                else if (word1[i] == word2[j]) steps[i][j] = steps[i + 1][j + 1];
                else steps[i][j] = 1 + min(steps[i + 1][j], steps[i][j + 1]);
            }
        }
        return steps[0][0];
    }
};
