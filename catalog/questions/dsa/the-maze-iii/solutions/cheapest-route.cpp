#include <map>
#include <queue>
#include <string>
#include <tuple>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestInstructions(vector<vector<int>>& maze, vector<int>& ball, vector<int>& hole) {
        int rows = maze.size(), cols = maze[0].size();
        pair<int, int> target = {hole[0], hole[1]};
        // Each state is (distance, letters, cell); the queue takes the shortest, then the smallest letters.
        using State = tuple<int, string, pair<int, int>>;
        priority_queue<State, vector<State>, greater<State>> heap;
        map<pair<int, int>, pair<int, string>> best;
        best[{ball[0], ball[1]}] = {0, ""};
        heap.push({0, "", {ball[0], ball[1]}});
        const int dr[4] = {1, 0, 0, -1};
        const int dc[4] = {0, -1, 1, 0};
        const char letter[4] = {'d', 'l', 'r', 'u'};
        while (!heap.empty()) {
            auto [dist, letters, cell] = heap.top();
            heap.pop();
            if (best[cell] != make_pair(dist, letters)) continue;
            if (cell == target) return letters;
            for (int k = 0; k < 4; k++) {
                int nr = cell.first, nc = cell.second, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols &&
                       maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                    // Rolling over the hole drops the ball in it, so the roll ends there.
                    if (nr == target.first && nc == target.second) break;
                }
                if (cells == 0) continue;
                pair<int, string> state = {dist + cells, letters + letter[k]};
                auto it = best.find({nr, nc});
                if (it == best.end() || state < it->second) {
                    best[{nr, nc}] = state;
                    heap.push({state.first, state.second, {nr, nc}});
                }
            }
        }
        return "impossible";
    }
};
