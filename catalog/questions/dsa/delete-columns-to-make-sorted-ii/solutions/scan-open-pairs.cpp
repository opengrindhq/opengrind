#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletionSize(vector<string>& strs) {
        int n = (int)strs.size(), m = (int)strs[0].size();
        vector<bool> tied(n - 1, true);  // tied[i]: words i and i + 1 match on every column kept so far
        int deleted = 0;
        for (int c = 0; c < m; c++) {
            bool breaks = false;
            for (int i = 0; i + 1 < n; i++) {
                char upper = strs[i][c], lower = strs[i + 1][c];
                if (tied[i] && upper > lower) {
                    breaks = true;
                    break;
                }
            }
            if (breaks) {
                deleted++;
                continue;
            }
            for (int i = 0; i + 1 < n; i++)
                if (strs[i][c] < strs[i + 1][c]) tied[i] = false;
        }
        return deleted;
    }
};
