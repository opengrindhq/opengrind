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
        for (int p = 0; p < n; p++) {
            best[p][p].assign(k + 1, 1);
        }
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                char first = s[i], last = s[j];
                int gap = abs(first - last);
                // The shorter way around the alphabet, since it wraps from a to z.
                int cost = min(gap, 26 - gap);
                // Drop the first letter or the last letter.
                const vector<int>& withoutFirst = best[i + 1][j];
                const vector<int>& withoutLast = best[i][j - 1];
                vector<int> row(k + 1);
                for (int c = 0; c <= k; c++) {
                    row[c] = max(withoutFirst[c], withoutLast[c]);
                }
                // Keep both ends as a matched pair, paying its cost, and add the best palindrome inside.
                for (int c = cost; c <= k; c++) {
                    int inside = length > 2 ? best[i + 1][j - 1][c - cost] : 0;
                    row[c] = max(row[c], inside + 2);
                }
                best[i][j] = row;
            }
        }
        return best[0][n - 1][k];
    }
};
