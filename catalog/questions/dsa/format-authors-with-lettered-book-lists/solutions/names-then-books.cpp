#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> formatAuthors(vector<vector<string>>& authors) {
        // First, every author's numbered line.
        vector<string> out;
        for (size_t i = 0; i < authors.size(); i++) {
            out.push_back(to_string(i + 1) + ". " + authors[i][0]);
        }
        // Then slip each author's books in below that author's line.
        size_t at = 0;
        for (const vector<string>& row : authors) {
            at++;
            for (size_t position = 0; position + 1 < row.size(); position++) {
                const string& book = row[position + 1];
                char letter = (char)('A' + position);
                out.insert(out.begin() + at, string(1, letter) + ". " + book);
                at++;
            }
        }
        return out;
    }
};
