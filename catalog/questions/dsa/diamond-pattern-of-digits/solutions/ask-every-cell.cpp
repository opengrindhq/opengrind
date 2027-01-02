#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> diamond(int n) {
        int width = 2 * n - 1;
        int middle = n - 1;
        vector<string> canvas(width, string(width, ' '));
        for (int r = 0; r < width; r++) {
            int row_away = abs(r - middle);
            for (int c = 0; c < width; c++) {
                int col_away = abs(c - middle);
                int away = row_away + col_away;
                if (away <= middle) {
                    int p = c - row_away;
                    int digit = p % 9 + 1;
                    canvas[r][c] = char('0' + digit);
                }
            }
        }
        vector<string> lines;
        for (string cells : canvas) {
            while (!cells.empty() && cells.back() == ' ') cells.pop_back();
            lines.push_back(cells);
        }
        return lines;
    }
};
