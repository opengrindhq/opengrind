#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> printPyramid(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string letters;
            for (int k = 0; k < i; k++) {
                if (k > 0) letters += ' ';
                letters += (char)('A' + k);
            }
            int side = n - i;  // one space on each side for every row still below
            string pad(side, ' ');
            rows.push_back(pad + letters + pad);
        }
        return rows;
    }
};
