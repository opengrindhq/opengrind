#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubstrings(string s, string t) {
        int n = s.size(), m = t.size();
        // before[i][j]: how many letters match directly left of s[i] and t[j].
        vector<vector<int>> before(n + 1, vector<int>(m + 1, 0));
        for (int i = 1; i <= n; i++)
            for (int j = 1; j <= m; j++)
                if (s[i - 1] == t[j - 1]) before[i][j] = before[i - 1][j - 1] + 1;
        // after[i][j]: how many letters match starting at s[i] and t[j].
        vector<vector<int>> after(n + 1, vector<int>(m + 1, 0));
        for (int i = n - 1; i >= 0; i--)
            for (int j = m - 1; j >= 0; j--)
                if (s[i] == t[j]) after[i][j] = after[i + 1][j + 1] + 1;
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (s[i] != t[j]) {
                    int starts = before[i][j] + 1;        // begin at the difference, or up to before[i][j] letters earlier
                    int ends = after[i + 1][j + 1] + 1;   // end at the difference, or that many letters later
                    int pairs = starts * ends;
                    total += pairs;
                }
            }
        }
        return total;
    }
};
