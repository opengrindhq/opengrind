#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> formatAuthors(vector<vector<string>>& authors) {
        vector<string> out;
        for (size_t i = 0; i < authors.size(); i++) {
            out.push_back(to_string(i + 1) + ". " + authors[i][0]);
            for (size_t j = 1; j < authors[i].size(); j++) {
                char letter = (char)('A' + (j - 1));
                out.push_back(string(1, letter) + ". " + authors[i][j]);
            }
        }
        return out;
    }
};
