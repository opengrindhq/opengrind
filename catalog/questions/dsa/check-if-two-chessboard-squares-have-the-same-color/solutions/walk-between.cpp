#include <string>
using namespace std;

class Solution {
public:
    bool checkTwoChessboards(string coordinate1, string coordinate2) {
        int column = coordinate1[0] - 'a' + 1, row = coordinate1[1] - '0';
        int endColumn = coordinate2[0] - 'a' + 1, endRow = coordinate2[1] - '0';
        bool same = true;
        while (column != endColumn || row != endRow) {
            if (column != endColumn) {
                column += column < endColumn ? 1 : -1;
            } else {
                row += row < endRow ? 1 : -1;
            }
            same = !same;  // squares that share a side never share a color
        }
        return same;
    }
};
