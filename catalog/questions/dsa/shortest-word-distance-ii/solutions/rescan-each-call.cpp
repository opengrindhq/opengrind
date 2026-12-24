#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class WordDistance {
    vector<string> words;

public:
    WordDistance(vector<string>& words) : words(words) {}

    int shortest(string word1, string word2) {
        // Reads the whole list again on every question.
        int best = (int)words.size(), last1 = -1, last2 = -1;
        for (int i = 0; i < (int)words.size(); i++) {
            const string& word = words[i];
            if (word == word1) {
                last1 = i;
                if (last2 != -1) {
                    int gap = i - last2;
                    best = min(best, gap);
                }
            } else if (word == word2) {
                last2 = i;
                if (last1 != -1) {
                    int gap = i - last1;
                    best = min(best, gap);
                }
            }
        }
        return best;
    }
};
