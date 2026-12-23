#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isMatch(string s, string p) {
        int m = s.size(), n = p.size();
        // ok[i][j]: does s from i onward match p from j onward?
        vector<vector<bool>> ok(m + 1, vector<bool>(n + 1, false));
        ok[m][n] = true;
        for (int i = m; i >= 0; --i) {
            for (int j = n - 1; j >= 0; --j) {
                bool first = i < m && (p[j] == s[i] || p[j] == '.');
                bool matches;
                if (j + 1 < n && p[j + 1] == '*') {
                    bool skip = ok[i][j + 2];                   // zero copies
                    bool take = !skip && first && ok[i + 1][j];  // one more copy, same star
                    matches = skip || take;
                } else {
                    matches = first && ok[i + 1][j + 1];
                }
                ok[i][j] = matches;
            }
        }
        return ok[0][0];
    }
};
