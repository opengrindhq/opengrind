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
            string pad(n - i, ' ');
            rows.push_back(pad + letters + pad);
        }
        return rows;
    }
};
