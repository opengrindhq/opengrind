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
                vector<int> letterToDigit(26, -1), digitToLetter(10, -1);
                bool ok = true;
                for (int i = 0; i < pr && ok; i++) {
                    for (int j = 0; j < pc && ok; j++) {
                        char ch = pattern[i][j];
                        int d = matrix[top + i][left + j];
                        if (ch >= '0' && ch <= '9') {
                            ok = (ch - '0' == d);
                        } else if (letterToDigit[ch - 'a'] != -1) {
                            ok = (letterToDigit[ch - 'a'] == d);
                        } else if (digitToLetter[d] != -1) {
                            ok = false;
                        } else {
                            letterToDigit[ch - 'a'] = d;
                            digitToLetter[d] = ch - 'a';
                        }
                    }
                }
                if (ok) return {top, left};
            }
        }
        return {-1, -1};
    }
};
