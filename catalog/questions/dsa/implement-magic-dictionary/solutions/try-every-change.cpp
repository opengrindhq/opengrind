#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class MagicDictionary {
    unordered_set<string> words;

public:
    MagicDictionary() {}

    void buildDict(vector<string>& dictionary) {
        words = unordered_set<string>(dictionary.begin(), dictionary.end());
    }

    bool search(string searchWord) {
        const string alphabet = "abcdefghijklmnopqrstuvwxyz";
        for (size_t i = 0; i < searchWord.size(); i++) {
            int own = searchWord[i] - 'a';
            for (int change = 0; change < 26; change++) {
                if (change == own) {
                    continue;
                }
                string candidate = searchWord;
                candidate[i] = alphabet[change];
                if (words.count(candidate)) {
                    return true;
                }
            }
        }
        return false;
    }
};
