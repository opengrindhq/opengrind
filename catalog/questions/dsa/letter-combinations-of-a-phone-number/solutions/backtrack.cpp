#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> letterCombinations(string digits) {
        vector<string> words;
        if (digits.empty()) return words;
        string word;
        choose(digits, 0, word, words);
        return words;
    }

private:
    void choose(const string& digits, size_t position, string& word, vector<string>& words) {
        static const char* keypad[10] = {"", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        if (position == digits.size()) {
            words.push_back(word);
            return;
        }
        const string letters = keypad[digits[position] - '0'];
        for (char letter : letters) {
            word.push_back(letter);
            choose(digits, position + 1, word, words);
            word.pop_back();
        }
    }
};
