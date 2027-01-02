#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> letterRows(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string row;
            for (int j = 0; j < n; j++) {
                char letter = (char)('A' + j);
                int back = n - j;
                if (back <= i) row += letter;
            }
            rows.push_back(row);
        }
        return rows;
    }
};
