#include <algorithm>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    void reverseWords(vector<char>& s) {
        // Not in place: the words are copied out, reversed, and copied back.
        vector<string> words;
        istringstream sentence(string(s.begin(), s.end()));
        string piece;
        while (getline(sentence, piece, ' ')) {
            words.push_back(piece);
        }
        reverse(words.begin(), words.end());
        int end = 0;
        for (const string& word : words) {
            if (end > 0) s[end++] = ' ';
            for (char letter : word) s[end++] = letter;
        }
    }
};
