#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> wordSquares(vector<string>& words) {
        int size = words[0].size();
        vector<vector<string>> squares;
        vector<string> rows;
        extend(size, words, rows, squares);
        return squares;
    }

private:
    void extend(int size, const vector<string>& words, vector<string>& rows, vector<vector<string>>& squares) {
        int k = rows.size();
        if (k == size) {
            vector<string> square = rows;
            squares.push_back(square);
            return;
        }
        // Row k must start with the letters that column k already holds.
        string prefix;
        for (const string& row : rows) prefix += row[k];
        for (const string& word : words) {
            if (word.compare(0, prefix.size(), prefix) == 0) {
                rows.push_back(word);
                extend(size, words, rows, squares);
                rows.pop_back();
            }
        }
    }
};
