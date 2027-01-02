#include <algorithm>
#include <string>
#include <utility>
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
        const pair<char, int> order[] = {{'E', x}, {'N', y}, {'S', -y}, {'W', -x}};
        for (const auto& [letter, steps] : order) {
            int need = max(steps, 0);
            out += string(need, letter);
        }
        return out;
    }
};
