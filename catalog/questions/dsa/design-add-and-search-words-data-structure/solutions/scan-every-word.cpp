#include <string>
#include <vector>
using namespace std;

class WordDictionary {
    vector<string> words;

public:
    WordDictionary() {}

    void addWord(string word) {
        words.push_back(word);
    }

    bool search(string word) {
        for (size_t i = 0; i < words.size(); i++) {
            const string& stored = words[i];
            size_t j = 0;  // how many letters agree so far, where a dot agrees with any letter
            if (stored.size() != word.size()) continue;  // a word of another length can never match
            while (j < word.size() && (word[j] == '.' || word[j] == stored[j])) j++;
            if (j == word.size()) return true;
        }
        return false;
    }
};
