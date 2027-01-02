#include <queue>
#include <set>
#include <string>
#include <utility>
using namespace std;

class Solution {
    static pair<int, int> endOf(const string& route) {
        int x = 0, y = 0;
        for (char m : route) {
            if (m == 'E') x++;
            else if (m == 'W') x--;
            else if (m == 'N') y++;
            else y--;
        }
        return {x, y};
    }

public:
    string shortestRoute(string moves) {
        const char letters[] = {'E', 'N', 'S', 'W'};
        const int dx[] = {1, 0, 0, -1};
        const int dy[] = {0, 1, -1, 0};
        pair<int, int> finish = endOf(moves);
        queue<string> waiting;
        set<pair<int, int>> found;
        waiting.push("");
        found.insert({0, 0});
        while (!waiting.empty()) {
            string route = waiting.front();
            waiting.pop();
            pair<int, int> end = endOf(route);
            if (end == finish) return route;
            for (int i = 0; i < 4; i++) {
                pair<int, int> cell = {end.first + dx[i], end.second + dy[i]};
                if (found.insert(cell).second) waiting.push(route + letters[i]);
            }
        }
        return "";
    }
};
