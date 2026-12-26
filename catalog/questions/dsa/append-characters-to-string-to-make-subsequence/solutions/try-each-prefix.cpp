#include <string>
using namespace std;

class Solution {
    // Looks for the letters of part in s, in order, from the front of s.
    bool isSubsequence(const string& part, const string& s) {
        size_t found = 0;
        for (size_t i = 0; i < s.size() && found < part.size(); i++) {
            if (s[i] == part[found]) found++;
        }
        return found == part.size();
    }

public:
    int appendCharacters(string s, string t) {
        for (int length = (int)t.size(); length >= 0; length--) {
            string prefix = t.substr(0, length);
            if (isSubsequence(prefix, s)) return (int)t.size() - length;
        }
        return (int)t.size();
    }
};
