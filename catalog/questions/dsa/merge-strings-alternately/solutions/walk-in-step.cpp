#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string mergeAlternately(string word1, string word2) {
        string out;
        size_t longer = max(word1.size(), word2.size());
        for (size_t i = 0; i < longer; i++) {
            if (i < word1.size()) out += word1[i];
            if (i < word2.size()) out += word2[i];
        }
        return out;
    }
};
