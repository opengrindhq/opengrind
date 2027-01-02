#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> formatAuthors(vector<vector<string>>& authors) {
        vector<string> out;
        for (size_t i = 0; i < authors.size(); i++) {
            size_t number = i + 1;
            const vector<string>& row = authors[i];
            out.push_back(to_string(number) + ". " + row[0]);
            // position counts the books before this one, so it starts at 0 for each author.
            for (size_t position = 0; position + 1 < row.size(); position++) {
                const string& book = row[position + 1];
                char letter = (char)('A' + position);
                out.push_back(string(1, letter) + ". " + book);
            }
        }
        return out;
    }
};
