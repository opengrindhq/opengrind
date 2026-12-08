#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindromicSubsequence(string s, int k) {
        int n = (int)s.size();
        // best[i][j][c]: the longest palindromic subsequence of s[i..j] that costs at most c operations.
        vector<vector<vector<int>>> best(n, vector<vector<int>>(n));
        for (int length = 1; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                if (i == j) {
                    best[i][j].assign(k + 1, 1);
                    continue;
                }
                int gap = abs(s[i] - s[j]);
                // The shorter way around the alphabet, since it wraps from a to z.
                int cost = min(gap, 26 - gap);
                vector<int> row(k + 1);
                for (int c = 0; c <= k; c++) {
                    row[c] = max(best[i + 1][j][c], best[i][j - 1][c]);
                }
                if (cost <= k) {
                    for (int c = cost; c <= k; c++) {
                        int inner = (j > i + 1) ? best[i + 1][j - 1][c - cost] : 0;
                        row[c] = max(row[c], inner + 2);
                    }
                }
                best[i][j] = row;
            }
        }
        return best[0][n - 1][k];
    }
};
