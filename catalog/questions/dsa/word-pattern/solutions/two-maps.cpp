#include <string>
#include <sstream>
#include <unordered_map>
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
        unordered_map<char, string> letterToWord;
        unordered_map<string, char> wordToLetter;
        for (size_t i = 0; i < pattern.size(); i++) {
            char letter = pattern[i];
            const string& word = words[i];
            if (letterToWord.count(letter) && letterToWord[letter] != word) {
                return false;
            }
            if (wordToLetter.count(word) && wordToLetter[word] != letter) {
                return false;
            }
            letterToWord[letter] = word;
            wordToLetter[word] = letter;
        }
        return true;
    }
};
