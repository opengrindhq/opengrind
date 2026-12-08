#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubstrings(string s, string t) {
        int n = s.size(), m = t.size();
        vector<vector<int>> before(n + 1, vector<int>(m + 1, 0));
        for (int i = 1; i <= n; i++)
            for (int j = 1; j <= m; j++)
                if (s[i - 1] == t[j - 1]) before[i][j] = before[i - 1][j - 1] + 1;
        vector<vector<int>> after(n + 1, vector<int>(m + 1, 0));
        for (int i = n - 1; i >= 0; i--)
            for (int j = m - 1; j >= 0; j--)
                if (s[i] == t[j]) after[i][j] = after[i + 1][j + 1] + 1;
        int total = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                if (s[i] != t[j]) total += (before[i][j] + 1) * (after[i + 1][j + 1] + 1);
        return total;
    }
};
