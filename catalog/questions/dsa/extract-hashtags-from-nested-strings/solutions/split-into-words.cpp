#include <cctype>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> extractHashtagStrings(vector<vector<string>>& rows) {
        vector<string> result;
        for (const auto& row : rows) {
            for (const auto& s : row) {
                stringstream words(s);
                string word;
                while (getline(words, word, ' ')) {
                    bool isTag = word.size() > 1 && word[0] == '#' && isalnum((unsigned char)word[1]);
                    if (isTag) {
                        result.push_back(s);
                        break;
                    }
                }
            }
        }
        return result;
    }
};
