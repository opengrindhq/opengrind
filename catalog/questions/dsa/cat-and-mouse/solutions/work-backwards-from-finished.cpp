#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int catMouseGame(vector<vector<int>>& graph) {
        const int UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;
        int n = (int)graph.size();
        // A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
        vector<vector<vector<int>>> result(2, vector<vector<int>>(n, vector<int>(n, UNDECIDED)));
        queue<tuple<int, int, int>> pending;
        // The chase is over once the mouse is in the hole or both share a node, whoever moves next.
        for (int mouse = 0; mouse < n; mouse++) {
            for (int cat = 1; cat < n; cat++) {
                if (mouse != 0 && mouse != cat) continue;
                for (int turn = 0; turn < 2; turn++) {
                    result[turn][mouse][cat] = mouse == 0 ? MOUSE_WINS : CAT_WINS;
                    pending.push(make_tuple(mouse, cat, turn));
                }
            }
        }
        // The cat may never enter the hole, so that neighbor is not one of its moves.
        vector<vector<int>> catMoves(n);
        for (int cat = 0; cat < n; cat++) {
            for (int node : graph[cat]) {
                if (node != 0) catMoves[cat].push_back(node);
            }
        }
        vector<vector<vector<int>>> movesLeft(2, vector<vector<int>>(n, vector<int>(n, 0)));
        for (int mouse = 0; mouse < n; mouse++) {
            for (int cat = 0; cat < n; cat++) {
                movesLeft[0][mouse][cat] = (int)graph[mouse].size();
                movesLeft[1][mouse][cat] = (int)catMoves[cat].size();
            }
        }
        while (!pending.empty()) {
            auto [mouse, cat, turn] = pending.front();
            pending.pop();
            int outcome = result[turn][mouse][cat];
            if (turn == 1) {
                // The mouse moved into `mouse` from `previous`, so that earlier position had the mouse to move.
                for (int previous : graph[mouse]) {
                    if (result[0][previous][cat] != UNDECIDED) continue;
                    movesLeft[0][previous][cat]--;
                    if (outcome == MOUSE_WINS || movesLeft[0][previous][cat] == 0) {
                        result[0][previous][cat] = outcome;
                        pending.push(make_tuple(previous, cat, 0));
                    }
                }
            } else {
                // The cat moved into `cat` from `previous`, so that earlier position had the cat to move.
                for (int previous : catMoves[cat]) {
                    if (result[1][mouse][previous] != UNDECIDED) continue;
                    movesLeft[1][mouse][previous]--;
                    if (outcome == CAT_WINS || movesLeft[1][mouse][previous] == 0) {
                        result[1][mouse][previous] = outcome;
                        pending.push(make_tuple(mouse, previous, 1));
                    }
                }
            }
        }
        return result[0][1][2];
    }
};
