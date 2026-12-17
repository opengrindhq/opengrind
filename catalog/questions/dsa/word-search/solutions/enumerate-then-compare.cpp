#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool exist(vector<vector<char>>& board, string word) {
        for (int r = 0; r < (int)board.size(); r++)
            for (int c = 0; c < (int)board[0].size(); c++) {
                vector<pair<int, int>> path = {{r, c}};
                if (extend(board, word, path)) return true;
            }
        return false;
    }

private:
    // Build every path of the word's length that starts with these cells, and compare each whole one.
    bool extend(vector<vector<char>>& board, const string& word, vector<pair<int, int>>& path) {
        if (path.size() == word.size()) {
            string letters;
            for (auto& cell : path) letters += board[cell.first][cell.second];
            return letters == word;
        }
        int r = path.back().first, c = path.back().second;
        const int sides[4][2] = {{r + 1, c}, {r - 1, c}, {r, c + 1}, {r, c - 1}};
        for (auto& side : sides) {
            int nr = side[0], nc = side[1];
            if (nr < 0 || nc < 0 || nr >= (int)board.size() || nc >= (int)board[0].size()) continue;
            if (find(path.begin(), path.end(), make_pair(nr, nc)) != path.end()) continue;
            path.push_back({nr, nc});
            bool found = extend(board, word, path);
            path.pop_back();
            if (found) return true;
        }
        return false;
    }
};
