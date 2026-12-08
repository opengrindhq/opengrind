#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletionSize(vector<string>& strs) {
        int n = (int)strs.size(), m = (int)strs[0].size();
        vector<bool> open(n - 1, true);  // open[i]: words i and i + 1 are not yet in order
        int deleted = 0;
        for (int c = 0; c < m; c++) {
            bool breaks = false;
            for (int i = 0; i + 1 < n; i++)
                if (open[i] && strs[i][c] > strs[i + 1][c]) breaks = true;
            if (breaks) {
                deleted++;
                continue;
            }
            for (int i = 0; i + 1 < n; i++)
                if (strs[i][c] < strs[i + 1][c]) open[i] = false;
        }
        return deleted;
    }
};
