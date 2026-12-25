#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPathCrossing(string path) {
        int x = 0, y = 0;
        vector<pair<int, int>> visited = {{0, 0}};
        for (char move : path) {
            if (move == 'N') y++;
            else if (move == 'S') y--;
            else if (move == 'E') x++;
            else x--;
            for (size_t j = 0; j < visited.size(); j++) {
                if (visited[j].first == x && visited[j].second == y) return true;
            }
            visited.push_back({x, y});
        }
        return false;
    }
};
