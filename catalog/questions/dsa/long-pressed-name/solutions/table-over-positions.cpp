#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isLongPressedName(string name, string typed) {
        int n = name.size(), m = typed.size();
        // ok[i][j]: the first i name letters can give the first j typed letters.
        vector<vector<bool>> ok(n + 1, vector<bool>(m + 1, false));
        ok[0][0] = true;
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= m; j++) {
                char letter = typed[j - 1];
                if (name[i - 1] == letter) {
                    bool first = ok[i - 1][j - 1];  // this letter is the first one from its key press
                    bool held = ok[i][j - 1];  // the key was already down
                    bool can = first || held;
                    ok[i][j] = can;
                }
            }
        }
        return ok[n][m];
    }
};
