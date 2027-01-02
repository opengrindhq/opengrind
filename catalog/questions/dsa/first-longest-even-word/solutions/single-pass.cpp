#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string firstLongestEvenWord(string text) {
        vector<string> words;
        istringstream in(text);
        string word;
        while (in >> word) words.push_back(word);

        int bestAt = -1;  // where the kept word is; -1 while there is none
        int bestLen = 0;
        for (int i = 0; i < (int)words.size(); i++) {
            int n = words[i].size();
            int spare = n % 2;  // 1 when one letter is left without a partner
            if (spare == 0 && n > bestLen) {
                bestAt = i;
                bestLen = n;
            }
        }
        return bestAt == -1 ? "00" : words[bestAt];
    }
};
