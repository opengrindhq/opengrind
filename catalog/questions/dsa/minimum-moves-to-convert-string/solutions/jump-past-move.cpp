#include <string>
using namespace std;

class Solution {
public:
    int minimumMoves(string s) {
        int moves = 0;
        size_t i = 0;
        while (i < s.size()) {
            if (s[i] == 'X') {
                moves++;
                i += 3;
            } else {
                i++;
            }
        }
        return moves;
    }
};
