#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindrome(string word1, string word2) {
        int split = (int)word1.size();
        string s = word1 + word2;
        int n = (int)s.size();
        int best = 0;
        vector<int> below(n, 0), row(n, 0);
        for (int i = n - 1; i >= 0; i--) {
            fill(row.begin(), row.end(), 0);
            row[i] = 1;
            for (int j = i + 1; j < n; j++) {
                if (s[i] == s[j]) {
                    row[j] = below[j - 1] + 2;
                    // Only a pair with its left letter in word1 and its right letter in word2 may score.
                    if (i < split && split <= j) best = max(best, row[j]);
                } else {
                    row[j] = max(below[j], row[j - 1]);
                }
            }
            swap(row, below);
        }
        return best;
    }
};
