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
        string word;
        while (in >> word) {
            words.push_back(word);
        }
        if (words.size() != pattern.size()) {
            return false;
        }
        unordered_map<char, string> letterToWord;
        unordered_map<string, char> wordToLetter;
        for (size_t i = 0; i < pattern.size(); i++) {
            char letter = pattern[i];
            const string& w = words[i];
            if (letterToWord.count(letter) && letterToWord[letter] != w) {
                return false;
            }
            if (wordToLetter.count(w) && wordToLetter[w] != letter) {
                return false;
            }
            letterToWord[letter] = w;
            wordToLetter[w] = letter;
        }
        return true;
    }
};
