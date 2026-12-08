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
        int n = words.size();
        if (n == 1) return words[0] + string(spaces, ' ');
        int gap = spaces / (n - 1);
        int leftover = spaces % (n - 1);
        string out;
        for (int i = 0; i < n; i++) {
            if (i) out += string(gap, ' ');
            out += words[i];
        }
        return out + string(leftover, ' ');
    }
};
