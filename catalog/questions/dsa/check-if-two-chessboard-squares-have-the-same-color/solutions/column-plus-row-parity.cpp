#include <string>
using namespace std;

class Solution {
public:
    bool checkTwoChessboards(string coordinate1, string coordinate2) {
        auto shade = [](const string& square) {
            return (square[0] - 'a' + 1 + square[1] - '0') % 2;
        };
        return shade(coordinate1) == shade(coordinate2);
    }
};
