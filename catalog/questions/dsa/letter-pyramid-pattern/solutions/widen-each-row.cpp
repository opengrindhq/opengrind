#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> printPyramid(int n) {
        int width = 2 * n - 1;
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string letters;
            for (int k = 0; k < i; k++) {
                if (k > 0) letters += ' ';
                letters += (char)('A' + k);
            }
            rows.push_back(letters);
        }
        for (int i = 1; i <= n; i++) {
            string row = rows[i - 1];
            while ((int)row.size() < width) {
                row = ' ' + row + ' ';  // copies the whole row to add two spaces
                rows[i - 1] = row;
            }
        }
        return rows;
    }
};
