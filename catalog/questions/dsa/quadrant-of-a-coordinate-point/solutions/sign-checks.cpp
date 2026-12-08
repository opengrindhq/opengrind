#include <string>
using namespace std;

class Solution {
public:
    string quadrant(int x, int y) {
        if (x == 0 && y == 0) return "Origin";
        if (y == 0) return "x axis";
        if (x == 0) return "y axis";
        if (x > 0 && y > 0) return "1st Quadrant";
        if (x < 0 && y > 0) return "2nd Quadrant";
        if (x < 0 && y < 0) return "3rd Quadrant";
        return "4th Quadrant";
    }
};
