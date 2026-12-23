#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string convert(string s, int numRows) {
        if (numRows == 1) {
            return s;
        }
        int n = s.size();
        int bottom = numRows - 1;
        int period = 2 * bottom;  // letters in one trip down and back up
        vector<int> rowOf;
        for (int i = 0; i < n; i++) {
            int k = i % period;  // the letter's place in its trip
            int row = k <= bottom ? k : period - k;
            rowOf.push_back(row);
        }
        string result;
        for (int r = 0; r < numRows; r++) {
            for (int i = 0; i < n; i++) {
                if (rowOf[i] == r) {
                    result.push_back(s[i]);
                }
            }
        }
        return result;
    }
};
