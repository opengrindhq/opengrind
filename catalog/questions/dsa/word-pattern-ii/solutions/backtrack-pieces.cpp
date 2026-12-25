#include <map>
#include <set>
#include <string>
using namespace std;

class Solution {
    string pattern, s;
    map<char, string> toPiece;
    set<string> used;

    bool go(int p, int pos) {
        if (p == (int)pattern.size()) {
            bool done = pos == (int)s.size();
            return done;
        }
        char ch = pattern[p];
        if (toPiece.count(ch)) {
            string piece = toPiece[ch];
            int end = pos + (int)piece.size();
            bool allowed = s.compare(pos, piece.size(), piece) == 0;
            return allowed && go(p + 1, end);
        }
        for (int end = pos + 1; end <= (int)s.size(); end++) {
            string piece = s.substr(pos, end - pos);
            bool allowed = used.count(piece) == 0;
            if (!allowed) continue;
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
