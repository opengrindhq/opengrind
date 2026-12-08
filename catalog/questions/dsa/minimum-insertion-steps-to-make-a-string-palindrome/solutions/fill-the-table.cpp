#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minInsertions(string s) {
        int n = (int)s.size();
        // cost[i][j]: the fewest insertions that make s[i..j] a palindrome.
        vector<vector<int>> cost(n, vector<int>(n, 0));
        for (int i = n - 2; i >= 0; i--) {
            for (int j = i + 1; j < n; j++) {
                if (s[i] == s[j]) cost[i][j] = cost[i + 1][j - 1];
                else cost[i][j] = 1 + min(cost[i + 1][j], cost[i][j - 1]);
            }
        }
        return cost[0][n - 1];
    }
};
