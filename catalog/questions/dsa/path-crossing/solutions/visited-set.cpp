#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool isPathCrossing(string path) {
        int x = 0, y = 0;
        unordered_set<string> visited = {"0,0"};
        for (char move : path) {
            if (move == 'N') y++;
            else if (move == 'S') y--;
            else if (move == 'E') x++;
            else x--;
            string key = to_string(x) + "," + to_string(y);
            if (visited.count(key)) return true;
            visited.insert(key);
        }
        return false;
    }
};
