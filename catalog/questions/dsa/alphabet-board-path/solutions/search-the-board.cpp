#include <queue>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string alphabetBoardPath(string target) {
        const vector<string> board = {"abcde", "fghij", "klmno", "pqrst", "uvwxy", "z"};
        const string keys = "UDLR";
        const int moves[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        string out;
        int r = 0, c = 0;
        for (char ch : target) {
            // found: each letter reached so far, with the keys that reach it from the last letter typed.
            unordered_map<char, string> found;
            found[board[r][c]] = "";
            queue<pair<int, int>> waiting;
            waiting.push({r, c});
            while (!waiting.empty()) {
                r = waiting.front().first;
                c = waiting.front().second;
                waiting.pop();
                char letter = board[r][c];
                if (letter == ch) break;
                for (int k = 0; k < 4; k++) {
                    int nr = r + moves[k][0], nc = c + moves[k][1];
                    if (nr >= 0 && nr < (int)board.size() && nc >= 0 && nc < (int)board[nr].size()) {
                        char beside = board[nr][nc];
                        if (!found.count(beside)) {
                            found[beside] = found[letter] + keys[k];
                            waiting.push({nr, nc});
                        }
                    }
                }
            }
            out += found[ch] + '!';
        }
        return out;
    }
};
