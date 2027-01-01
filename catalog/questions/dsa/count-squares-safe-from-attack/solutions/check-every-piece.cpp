#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countSafeSquares(int n, vector<vector<int>>& knights, vector<vector<int>>& rooks, vector<vector<int>>& bishops, vector<vector<int>>& queens) {
        vector<pair<char, vector<vector<int>>*>> groups = {{'N', &knights}, {'R', &rooks}, {'B', &bishops}, {'Q', &queens}};
        vector<vector<int>> pieces;
        vector<vector<bool>> occupied(n, vector<bool>(n, false));
        for (auto& [kind, group] : groups) {
            for (auto& p : *group) {
                pieces.push_back({p[0], p[1], kind});
                occupied[p[0]][p[1]] = true;
            }
        }
        int count = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (occupied[r][c]) continue;
                vector<pair<int, int>> attackers;
                for (auto& piece : pieces) {
                    int pr = piece[0], pc = piece[1], kind = piece[2];
                    int down = r - pr, across = c - pc;
                    if (kind == 'N') {
                        if (abs(down * across) == 2) attackers.push_back({pr, pc});
                        continue;
                    }
                    bool straight = down == 0 || across == 0;
                    bool diagonal = abs(down) == abs(across);
                    if (!((straight && kind != 'B') || (diagonal && kind != 'R'))) continue;
                    // One step from the piece towards the square. Any piece met before the square blocks the attack.
                    int dr = (down > 0) - (down < 0), dc = (across > 0) - (across < 0);
                    int nr = pr + dr, nc = pc + dc;
                    while ((nr != r || nc != c) && !occupied[nr][nc]) {
                        nr += dr;
                        nc += dc;
                    }
                    if (nr == r && nc == c) attackers.push_back({pr, pc});
                }
                if (attackers.empty()) count++;
            }
        }
        return count;
    }
};
