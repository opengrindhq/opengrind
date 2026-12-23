#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reverseWords(string s) {
        istringstream in(s);
        vector<string> words;
        string word;
        while (in >> word) {
            words.push_back(word);
        }
        string out;
        for (int i = (int)words.size() - 1; i >= 0; i--) {
            out += words[i];
            if (i > 0) out += " ";
        }
        return out;
    }
};
