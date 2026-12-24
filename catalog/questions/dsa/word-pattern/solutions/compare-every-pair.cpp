#include <string>
#include <sstream>
#include <vector>
using namespace std;

class Solution {
public:
    bool wordPattern(string pattern, string s) {
        vector<string> words;
        istringstream in(s);
        string piece;
        while (in >> piece) {
            words.push_back(piece);
        }
        if (words.size() != pattern.size()) {
            return false;
        }
        size_t m = words.size();
        for (size_t i = 0; i < m; i++) {
            for (size_t j = 0; j < m; j++) {
                bool sameLetter = pattern[i] == pattern[j];
                bool sameWord = words[i] == words[j];
                if (sameLetter != sameWord) {
                    return false;
                }
            }
        }
        return true;
    }
};
