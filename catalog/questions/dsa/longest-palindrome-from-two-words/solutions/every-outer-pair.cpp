#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // The longest palindrome that letters start to end can make, skipping any. 0 when there are no letters.
    int longestInside(const string& s, int start, int end) {
        if (start > end) return 0;
        int n = (int)s.size();
        vector<int> under(n, 0), row(n, 0);
        for (int a = end; a >= start; a--) {
            fill(row.begin(), row.end(), 0);
            row[a] = 1;
            for (int b = a + 1; b <= end; b++) {
                if (s[a] == s[b]) row[b] = under[b - 1] + 2;
                else row[b] = max(under[b], row[b - 1]);
            }
            swap(row, under);
        }
        return under[end];
    }

public:
    int longestPalindrome(string word1, string word2) {
        int split = (int)word1.size();
        string s = word1 + word2;
        int n = (int)s.size();
        int best = 0;
        for (int i = 0; i < split; i++) {
            for (int j = split; j < n; j++) {
                char first = s[i], last = s[j];
                if (first == last) {
                    int middle = longestInside(s, i + 1, j - 1);
                    int length = middle + 2;
                    best = max(best, length);
                }
            }
        }
        return best;
    }
};
