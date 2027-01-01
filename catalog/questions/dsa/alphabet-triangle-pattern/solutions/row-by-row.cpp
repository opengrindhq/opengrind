#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> alphabetTriangle(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            int start = i - 1;
            string row;
            for (int k = 0; k < i; k++) {
                int position = start + k;
                row += (char)('A' + position);
            }
            rows.push_back(row);
        }
        return rows;
    }
};
