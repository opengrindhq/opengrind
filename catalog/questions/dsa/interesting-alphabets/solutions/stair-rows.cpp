#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> letterRows(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            int first = n - i;
            string row;
            for (int j = first; j < n; j++) {
                char letter = (char)('A' + j);
                row += letter;
            }
            rows.push_back(row);
        }
        return rows;
    }
};
