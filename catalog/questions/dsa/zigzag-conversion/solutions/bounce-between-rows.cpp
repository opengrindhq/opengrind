#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string convert(string s, int numRows) {
        if (numRows == 1) {
            return s;
        }
        vector<string> rows(numRows);
        int row = 0, step = 1;
        for (char ch : s) {
            rows[row].push_back(ch);
            // Turn around at the top and at the bottom.
            if (row == 0) {
                step = 1;
            } else if (row == numRows - 1) {
                step = -1;
            }
            row += step;
        }
        string result;
        for (const string& r : rows) {
            result += r;
        }
        return result;
    }
};
