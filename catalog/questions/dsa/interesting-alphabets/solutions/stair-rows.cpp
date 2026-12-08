#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> letterRows(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string row;
            for (int j = n - i; j < n; j++) row += (char)('A' + j);
            rows.push_back(row);
        }
        return rows;
    }
};
