#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> printPattern(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string row(i, '2');
            row[0] = '1';
            row[i - 1] = '1';
            rows.push_back(row);
        }
        return rows;
    }
};
