#include <string>
using namespace std;

class Solution {
public:
    bool checkTwoChessboards(string coordinate1, string coordinate2) {
        auto shade = [](const string& square) {
            int column = square[0] - 'a' + 1;
            int row = square[1] - '0';
            int total = column + row;
            int remainder = total % 2;
            return remainder;
        };
        return shade(coordinate1) == shade(coordinate2);
    }
};
