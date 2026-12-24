#include <string>
using namespace std;

class Solution {
public:
    bool backspaceCompare(string s, string t) {
        int i = (int)s.size() - 1, j = (int)t.size() - 1;
        while (true) {
            i = keptIndex(s, i);
            j = keptIndex(t, j);
            if (i < 0 || j < 0) return i < 0 && j < 0;
            if (s[i] != t[j]) return false;
            i--;
            j--;
        }
    }

private:
    static int keptIndex(const string& text, int pos) {
        int skip = 0;
        while (pos >= 0) {
            char ch = text[pos];
            if (ch == '#') skip++;
            else if (skip > 0) skip--;
            else break;
            pos--;
        }
        return pos;
    }
};
