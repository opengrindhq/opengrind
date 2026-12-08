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
            string vert(abs(tr - r), tr > r ? 'D' : 'U');
            string horiz(abs(tc - c), tc > c ? 'R' : 'L');
            // z is alone in the sixth row under the first column, so reach its column before going down.
            out += (tr == 5) ? horiz + vert : vert + horiz;
            out.push_back('!');
            r = tr;
            c = tc;
        }
        return out;
    }
};
