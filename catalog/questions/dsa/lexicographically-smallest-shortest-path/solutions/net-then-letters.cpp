#include <string>
using namespace std;

class Solution {
public:
    string shortestRoute(string moves) {
        int x = 0, y = 0;
        for (char m : moves) {
            if (m == 'E') x++;
            else if (m == 'W') x--;
            else if (m == 'N') y++;
            else y--;
        }
        string out;
        if (x > 0) out += string(x, 'E');
        if (y > 0) out += string(y, 'N');
        if (y < 0) out += string(-y, 'S');
        if (x < 0) out += string(-x, 'W');
        return out;
    }
};
