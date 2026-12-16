#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<vector<bool>> seen;

    bool walk(vector<vector<char>>& board, int r, int c, const string& word, int i) {
        if (board[r][c] != word[i]) return false;
        int matched = i + 1;  // letters of the word spelled so far
        if (matched == (int)word.size()) return true;
        int rows = board.size(), cols = board[0].size();
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        seen[r][c] = true;
        bool spelled = false;
        for (int d = 0; d < 4 && !spelled; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc]) {
                spelled = walk(board, nr, nc, word, matched);
            }
        }
        seen[r][c] = false;
        return spelled;
    }

    bool onBoard(vector<vector<char>>& board, const string& word) {
        for (int r = 0; r < (int)board.size(); r++)
            for (int c = 0; c < (int)board[0].size(); c++)
                if (walk(board, r, c, word, 0)) return true;
        return false;
    }

public:
    vector<string> findWords(vector<vector<char>>& board, vector<string>& words) {
        seen.assign(board.size(), vector<bool>(board[0].size(), false));
        vector<string> found;
        for (const string& word : words) {
            if (onBoard(board, word)) found.push_back(word);
        }
        return found;
    }
};
