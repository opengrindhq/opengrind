#include <vector>
#include <string>
using namespace std;

class Solution {
public:
    vector<int> findPattern(vector<vector<int>>& matrix, vector<string>& pattern) {
        int rows = matrix.size(), cols = matrix[0].size();
        int pr = pattern.size(), pc = pattern[0].size();
        for (int top = 0; top + pr <= rows; top++) {
            for (int left = 0; left + pc <= cols; left++) {
                bool ok = true;
                // Number the block's cells from 0, row by row.
                for (int cell = 0; cell < pr * pc && ok; cell++) {
                    int i = cell / pc, j = cell % pc;
                    char ch = pattern[i][j];
                    int d = matrix[top + i][left + j];
                    if (ch >= '0' && ch <= '9') {
                        ok = (ch - '0' == d);
                        continue;
                    }
                    for (int earlier = 0; earlier < cell && ok; earlier++) {
                        int i2 = earlier / pc, j2 = earlier % pc;
                        char ch2 = pattern[i2][j2];
                        int d2 = matrix[top + i2][left + j2];
                        bool isLetter = ch2 >= 'a' && ch2 <= 'z';
                        // Same letter must mean same digit, and the other way round.
                        if (isLetter && (ch == ch2) != (d == d2)) ok = false;
                    }
                }
                if (ok) return {top, left};
            }
        }
        return {-1, -1};
    }
};
