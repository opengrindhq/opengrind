#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isScramble(string s1, string s2) {
        int n = s1.size();
        vector<vector<vector<char>>> memo(n, vector<vector<char>>(n, vector<char>(n + 1, 0)));
        return solve(s1, s2, 0, 0, n, memo);
    }

private:
    bool solve(const string& s1, const string& s2, int a, int b, int len,
               vector<vector<vector<char>>>& memo) {
        if (memo[a][b][len] != 0) return memo[a][b][len] == 1;
        bool ok = false;
        if (s1.compare(a, len, s2, b, len) == 0) {
            ok = true;
        } else {
            string x = s1.substr(a, len);
            string y = s2.substr(b, len);
            sort(x.begin(), x.end());
            sort(y.begin(), y.end());
            if (x == y) {
                for (int cut = 1; cut < len && !ok; cut++) {
                    if (solve(s1, s2, a, b, cut, memo) && solve(s1, s2, a + cut, b + cut, len - cut, memo)) {
                        ok = true;
                    } else if (solve(s1, s2, a, b + len - cut, cut, memo) &&
                               solve(s1, s2, a + cut, b, len - cut, memo)) {
                        ok = true;
                    }
                }
            }
        }
        memo[a][b][len] = ok ? 1 : 2;
        return ok;
    }
};
