#include <string>
using namespace std;

class Solution {
public:
    int appendCharacters(string s, string t) {
        int matched = 0;  // how many letters of t are already matched, in order
        for (char c : s) {
            if (matched < (int)t.size() && c == t[matched]) matched++;
        }
        return (int)t.size() - matched;
    }
};
