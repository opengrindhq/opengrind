#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    string alphabetBoardPath(string target) {
        string out;
        int r = 0, c = 0;
        for (char ch : target) {
            int i = ch - 'a';
            int tr = i / 5, tc = i % 5;
            int rows = abs(tr - r), cols = abs(tc - c);
            string vert(rows, tr > r ? 'D' : 'U');
            string horiz(cols, tc > c ? 'R' : 'L');
            // z is alone in the sixth row under the first column, so reach its column before going down.
            string route = tr == 5 ? horiz + vert : vert + horiz;
            out += route + '!';
            r = tr;
            c = tc;
        }
        return out;
    }
};
