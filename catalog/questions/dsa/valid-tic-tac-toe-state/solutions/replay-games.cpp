#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool validTicTacToe(vector<string>& board) {
        string target = board[0] + board[1] + board[2];
        int lines[8][3] = {{0, 1, 2}, {3, 4, 5}, {6, 7, 8}, {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, {0, 4, 8}, {2, 4, 6}};
        unordered_set<string> seen;
        vector<string> todo = {string(9, ' ')};
        while (!todo.empty()) {
            string state = todo.back();
            todo.pop_back();
            if (!seen.insert(state).second) continue;
            if (state == target) return true;
            bool won = false;
            for (auto& line : lines) {
                char who = state[line[0]];
                if (who != ' ' && who == state[line[1]] && who == state[line[2]]) won = true;
            }
            if (won) continue; // the game is over: no more marks
            int xCount = count(state.begin(), state.end(), 'X');
            int oCount = count(state.begin(), state.end(), 'O');
            char mark = xCount == oCount ? 'X' : 'O';
            for (int i = 0; i < 9; i++) {
                if (state[i] == ' ') {
                    string next = state;
                    next[i] = mark;
                    todo.push_back(next);
                }
            }
        }
        return false;
    }
};
