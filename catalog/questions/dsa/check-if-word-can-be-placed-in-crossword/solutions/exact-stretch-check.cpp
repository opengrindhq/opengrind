#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool placeWordInCrossword(vector<vector<char>>& board, string word) {
        return fitsAcross(board, word) || fitsDown(board, word);
    }

private:
    static bool fitsAcross(const vector<vector<char>>& board, const string& word) {
        for (size_t row = 0; row < board.size(); row++) {
            if (fitsInLine(board[row], word)) return true;
        }
        return false;
    }

    static bool fitsDown(const vector<vector<char>>& board, const string& word) {
        for (size_t col = 0; col < board[0].size(); col++) {
            vector<char> column;
            for (const auto& cells : board) column.push_back(cells[col]);
            if (fitsInLine(column, word)) return true;
        }
        return false;
    }

    // A stretch ends at a blocked cell, or just past the last cell. The word must fill one exactly.
    static bool fitsInLine(const vector<char>& line, const string& word) {
        int start = 0, size = line.size();
        for (int end = 0; end <= size; end++) {
            if (end == size || line[end] == '#') {
                vector<char> stretch(line.begin() + start, line.begin() + end);
                int length = stretch.size();
                if (length == (int)word.size()) {
                    bool forwards = fills(stretch, word);
                    bool backwards = fills(stretch, string(word.rbegin(), word.rend()));
                    if (forwards || backwards) return true;
                }
                start = end + 1;
            }
        }
        return false;
    }

    static bool fills(const vector<char>& stretch, const string& letters) {
        for (size_t k = 0; k < stretch.size(); k++) {
            char letter = letters[k];
            char cell = stretch[k];
            if (cell != ' ' && cell != letter) return false;
        }
        return true;
    }
};
