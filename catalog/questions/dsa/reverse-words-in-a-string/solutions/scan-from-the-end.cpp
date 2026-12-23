#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reverseWords(string s) {
        vector<string> words;
        int i = (int)s.size() - 1;
        while (i >= 0) {
            if (s[i] == ' ') {
                i--;
                continue;
            }
            int j = i;
            while (j >= 0 && s[j] != ' ') {
                j--;
            }
            int start = j + 1;  // j stopped on the space before the word, or at -1
            string word = s.substr(start, i - start + 1);
            words.push_back(word);
            i = j;
        }
        string out;
        for (int k = 0; k < (int)words.size(); k++) {
            if (k > 0) out += " ";
            out += words[k];
        }
        return out;
    }
};
