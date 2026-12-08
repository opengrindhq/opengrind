#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string addSpaces(string s, vector<int>& spaces) {
        string out;
        out.reserve(s.size() + spaces.size());
        size_t p = 0;
        for (size_t i = 0; i < s.size(); i++) {
            if (p < spaces.size() && spaces[p] == (int)i) {
                out += ' ';
                p++;
            }
            out += s[i];
        }
        return out;
    }
};
