#include <algorithm>
#include <string>
#include <vector>
#include <sstream>
using namespace std;

class Solution {
public:
    string reorderSpaces(string text) {
        vector<string> words;
        istringstream in(text);
        string w;
        while (in >> w) words.push_back(w);
        int spaces = count(text.begin(), text.end(), ' ');
        // One word has no gaps, so every space is a leftover.
        if (words.size() == 1) return words[0] + string(spaces, ' ');
        int gaps = (int)words.size() - 1;
        int each = spaces / gaps;
        int leftover = spaces % gaps;
        string line = words[0];
        for (int i = 1; i < (int)words.size(); i++) {
            line += string(each, ' ') + words[i];
        }
        line += string(leftover, ' ');
        return line;
    }
};
