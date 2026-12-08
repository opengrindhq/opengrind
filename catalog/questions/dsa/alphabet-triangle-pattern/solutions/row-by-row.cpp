#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> alphabetTriangle(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string row;
            for (int k = 0; k < i; k++) {
                row += (char)('A' + (i - 1) + k);
            }
            rows.push_back(row);
        }
        return rows;
    }
};
