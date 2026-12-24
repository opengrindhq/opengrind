#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> wordSquares(vector<string>& words) {
        int size = words[0].size();
        // Every word filed under each of its prefixes, so a row can be looked up by the letters it must start with.
        unordered_map<string, vector<string>> byPrefix;
        for (const string& word : words) {
            for (int end = 0; end <= size; end++) {
                byPrefix[word.substr(0, end)].push_back(word);
            }
        }
        vector<vector<string>> squares;
        vector<string> rows;
        extend(size, byPrefix, rows, squares);
        return squares;
    }

private:
    void extend(int size, const unordered_map<string, vector<string>>& byPrefix, vector<string>& rows,
               vector<vector<string>>& squares) {
        int k = rows.size();
        if (k == size) {
            vector<string> square = rows;
            squares.push_back(square);
            return;
        }
        // Row k must start with the letters that column k already holds.
        string prefix;
        for (const string& row : rows) prefix += row[k];
        auto found = byPrefix.find(prefix);
        if (found == byPrefix.end()) return;
        const vector<string>& candidates = found->second;
        for (const string& word : candidates) {
            rows.push_back(word);
            extend(size, byPrefix, rows, squares);
            rows.pop_back();
        }
    }
};
