#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool arrayStringsAreEqual(vector<string>& word1, vector<string>& word2) {
        size_t i = 0, j = 0, a = 0, b = 0;
        while (i < word1.size() && j < word2.size()) {
            char letter1 = word1[i][a], letter2 = word2[j][b];
            if (letter1 != letter2) return false;
            if (++a == word1[i].size()) { i++; a = 0; }
            if (++b == word2[j].size()) { j++; b = 0; }
        }
        return i == word1.size() && j == word2.size();
    }
};
