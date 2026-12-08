#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> snakeGrid(int n) {
        vector<string> rows;
        for (int r = 0; r < n; r++) {
            int start = r * n + 1;
            string line;
            for (int k = 0; k < n; k++) {
                int v = (r % 2 == 0) ? start + k : start + (n - 1 - k);
                if (k > 0) line += ' ';
                line += to_string(v);
            }
            rows.push_back(line);
        }
        return rows;
    }
};
