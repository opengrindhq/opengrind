#include <string>
using namespace std;

class Solution {
    // The letters that appear an odd number of times in s[from..to-1].
    string oddLetters(const string& s, size_t from, size_t to) {
        int counts[26] = {0};
        for (size_t i = from; i < to; i++) counts[s[i] - 'a']++;
        string odd;
        for (int letter = 0; letter < 26; letter++) {
            if (counts[letter] % 2 == 1) odd += char('a' + letter);
        }
        return odd;
    }

public:
    bool canSplit(string& s) {
        for (size_t cut = 1; cut < s.size(); cut++) {
            string leftOdd = oddLetters(s, 0, cut);
            string rightOdd = oddLetters(s, cut, s.size());
            if (leftOdd.size() <= 2 && rightOdd.size() <= 2) return true;
        }
        return false;
    }
};
