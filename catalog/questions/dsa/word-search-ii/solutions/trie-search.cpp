#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // Trie nodes: nxt[node][letter] is the child (0 means none; node 0 is the root).
    vector<array<int, 26>> nxt;
    vector<bool> endsHere;
    vector<string> wordAt;
    vector<string> found;

    void dfs(vector<vector<char>>& board, int r, int c, int parent) {
        char letter = board[r][c];
        if (letter == '#') return;  // already on the current path
        int child = nxt[parent][letter - 'a'];
        if (child == 0) return;
        if (endsHere[child]) {
            found.push_back(wordAt[child]);  // taken out once found
            endsHere[child] = false;
        }
        int rows = board.size(), cols = board[0].size();
        int dr[4] = {-1, 1, 0, 0};
        int dc[4] = {0, 0, -1, 1};
        board[r][c] = '#';
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) dfs(board, nr, nc, child);
        }
        board[r][c] = letter;
    }

public:
    vector<string> findWords(vector<vector<char>>& board, vector<string>& words) {
        nxt.assign(1, array<int, 26>{});
        endsHere.assign(1, false);
        wordAt.assign(1, "");
        for (const string& w : words) {
            int node = 0;
            for (char ch : w) {
                int k = ch - 'a';
                if (nxt[node][k] == 0) {
                    int fresh = (int)nxt.size();
                    nxt[node][k] = fresh;
                    nxt.push_back(array<int, 26>{});
                    endsHere.push_back(false);
                    wordAt.push_back("");
                }
                node = nxt[node][k];
            }
            endsHere[node] = true;
            wordAt[node] = w;
        }
        int rows = board.size(), cols = board[0].size();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                dfs(board, r, c, 0);
        return found;
    }
};
