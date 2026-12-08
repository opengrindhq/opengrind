#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int catMouseGame(vector<vector<int>>& graph) {
        const int UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;
        int n = (int)graph.size();
        auto stateIndex = [n](int mouse, int cat, int turn) { return (mouse * n + cat) * 2 + turn; };
        vector<int> result(2 * n * n, UNDECIDED);
        vector<int> movesLeft(2 * n * n, 0);
        for (int mouse = 0; mouse < n; mouse++) {
            for (int cat = 1; cat < n; cat++) {
                movesLeft[stateIndex(mouse, cat, 0)] = (int)graph[mouse].size();
                int catMoves = 0;
                for (int x : graph[cat]) {
                    if (x != 0) catMoves++;
                }
                movesLeft[stateIndex(mouse, cat, 1)] = catMoves;
            }
        }
        queue<tuple<int, int, int>> pending;
        for (int cat = 1; cat < n; cat++) {
            for (int turn = 0; turn < 2; turn++) {
                result[stateIndex(0, cat, turn)] = MOUSE_WINS;
                pending.push(make_tuple(0, cat, turn));
            }
        }
        for (int mouse = 1; mouse < n; mouse++) {
            for (int turn = 0; turn < 2; turn++) {
                result[stateIndex(mouse, mouse, turn)] = CAT_WINS;
                pending.push(make_tuple(mouse, mouse, turn));
            }
        }
        while (!pending.empty()) {
            auto [mouse, cat, turn] = pending.front();
            pending.pop();
            int outcome = result[stateIndex(mouse, cat, turn)];
            if (turn == 1) {
                for (int previous : graph[mouse]) {
                    int i = stateIndex(previous, cat, 0);
                    if (result[i]) continue;
                    if (outcome == MOUSE_WINS) {
                        result[i] = MOUSE_WINS;
                        pending.push(make_tuple(previous, cat, 0));
                    } else if (--movesLeft[i] == 0) {
                        result[i] = CAT_WINS;
                        pending.push(make_tuple(previous, cat, 0));
                    }
                }
            } else {
                for (int previous : graph[cat]) {
                    if (previous == 0) continue;
                    int i = stateIndex(mouse, previous, 1);
                    if (result[i]) continue;
                    if (outcome == CAT_WINS) {
                        result[i] = CAT_WINS;
                        pending.push(make_tuple(mouse, previous, 1));
                    } else if (--movesLeft[i] == 0) {
                        result[i] = MOUSE_WINS;
                        pending.push(make_tuple(mouse, previous, 1));
                    }
                }
            }
        }
        return result[stateIndex(1, 2, 0)];
    }
};
