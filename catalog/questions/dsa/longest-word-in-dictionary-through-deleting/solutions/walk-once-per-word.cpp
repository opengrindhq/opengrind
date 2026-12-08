#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string findLongestWord(string s, vector<string>& dictionary) {
        string best = "";
        for (const string& word : dictionary) {
            if (word.size() < best.size() || (word.size() == best.size() && word >= best)) continue;
            // Walk s once, matching the word's letters in order.
            size_t i = 0;
            for (char letter : s) {
                if (i < word.size() && letter == word[i]) i++;
            }
            if (i == word.size()) best = word;
        }
        return best;
    }
};
