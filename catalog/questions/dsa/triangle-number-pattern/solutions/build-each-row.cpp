#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> trianglePattern(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string text = to_string(i), row;
            for (int k = 0; k < i; k++) row += text;
            rows.push_back(row);
        }
        return rows;
    }
};
