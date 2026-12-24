#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string addSpaces(string s, vector<int>& spaces) {
        string result;
        result.reserve(s.size() + spaces.size());
        size_t p = 0;
        for (size_t i = 0; i < s.size(); i++) {
            char ch = s[i];
            if (p < spaces.size() && spaces[p] == (int)i) {
                result += ' ';
                p++;
            }
            result += ch;
        }
        return result;
    }
};
