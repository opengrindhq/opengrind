#include <string>
#include <vector>
using namespace std;

// True when the word, read forwards or backwards, fills this stretch of open cells exactly.
static bool fills(const vector<char>& stretch, const string& word, bool backwards) {
    int len = word.size();
    for (int k = 0; k < len; k++) {
        char letter = backwards ? word[len - 1 - k] : word[k];
        if (stretch[k] != ' ' && stretch[k] != letter) return false;
    }
    return true;
}

static bool fitsInLine(const vector<char>& line, const string& word) {
    int start = 0, size = line.size();
    for (int end = 0; end <= size; end++) {
        if (end == size || line[end] == '#') {
            vector<char> stretch(line.begin() + start, line.begin() + end);
            if ((int)stretch.size() == (int)word.size() &&
                (fills(stretch, word, false) || fills(stretch, word, true))) {
                return true;
            }
            start = end + 1;
        }
    }
    return false;
}

class Solution {
public:
    bool placeWordInCrossword(vector<vector<char>>& board, string word) {
        int m = board.size(), n = board[0].size();
        for (auto& row : board) {
            if (fitsInLine(row, word)) return true;
        }
        for (int j = 0; j < n; j++) {
            vector<char> column;
            for (int i = 0; i < m; i++) column.push_back(board[i][j]);
            if (fitsInLine(column, word)) return true;
        }
        return false;
    }
};
