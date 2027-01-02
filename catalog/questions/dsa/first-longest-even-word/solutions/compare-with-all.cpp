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

        for (int i = 0; i < (int)words.size(); i++) {
            int n = words[i].size();
            int spare = n % 2;  // 1 when one letter is left without a partner
            if (spare == 1) continue;
            int beatenBy = -1;  // where a longer even word is; -1 while none is found
            for (int j = 0; j < (int)words.size(); j++) {
                int m = words[j].size();
                if (m % 2 == 0 && m > n) {
                    beatenBy = j;
                    break;
                }
            }
            if (beatenBy == -1) return words[i];
        }
        return "00";
    }
};
