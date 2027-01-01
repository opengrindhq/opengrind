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
        vector<int> under(n, 0), row(n, 0); // under: the row for the stretches that start one letter later
        for (int i = n - 1; i >= 0; i--) {
            char first = s[i];
            fill(row.begin(), row.end(), 0);
            row[i] = 1;
            for (int j = i + 1; j < n; j++) {
                char last = s[j];
                if (first == last) {
                    int inside = under[j - 1];
                    row[j] = inside + 2;
                } else {
                    // Both ends can't stay: drop the first (below) or the last (left).
                    int below = under[j], left = row[j - 1];
                    row[j] = max(below, left);
                }
                // Only a pair with its first letter in word1 and its last in word2 may score.
                bool scores = first == last && i < split && split <= j;
                if (scores) best = max(best, row[j]);
            }
            swap(row, under);
        }
        return best;
    }
};
