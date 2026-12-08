#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> starTriangle(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            rows.push_back(string(i, '*'));
        }
        return rows;
    }
};
