#include <map>
#include <set>
#include <string>
using namespace std;

class Solution {
    string pattern, s;
    map<char, string> toPiece;
    set<string> used;

    bool go(int p, int pos) {
        if (p == (int)pattern.size()) return pos == (int)s.size();
        char ch = pattern[p];
        if (toPiece.count(ch)) {
            string piece = toPiece[ch];
            return s.compare(pos, piece.size(), piece) == 0 && go(p + 1, pos + (int)piece.size());
        }
        for (int end = pos + 1; end <= (int)s.size(); end++) {
            string piece = s.substr(pos, end - pos);
            if (used.count(piece)) continue;
            toPiece[ch] = piece;
            used.insert(piece);
            if (go(p + 1, end)) return true;
            toPiece.erase(ch);
            used.erase(piece);
        }
        return false;
    }

public:
    bool wordPatternMatch(string pattern, string s) {
        this->pattern = pattern;
        this->s = s;
        toPiece.clear();
        used.clear();
        return go(0, 0);
    }
};
