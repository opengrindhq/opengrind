#include <algorithm>
#include <string>
using namespace std;

class Solution {
    static const int INF = 1000000000;
    string s;
    int n = 0;

    // Written in rows of d letters, each group is a column. Compare every row with its mirror row.
    int changesFor(const string& piece, int d) {
        int rows = (int)piece.size() / d;
        int changes = 0;
        for (int group = 0; group < d; group++) {
            for (int top = 0; top < rows / 2; top++) {
                int bottom = rows - 1 - top;
                int i = top * d + group, j = bottom * d + group;
                char upper = piece[i], lower = piece[j];
                int differ = upper != lower ? 1 : 0;
                changes += differ;
            }
        }
        return changes;
    }

    // Fewest changes that make this piece a semi-palindrome. One letter has no d to try, so it stays at INF.
    int piecePrice(const string& piece) {
        int length = (int)piece.size();
        int price = INF;
        for (int d = 1; d < length; d++) {
            if (length % d == 0) price = min(price, changesFor(piece, d));
        }
        return price;
    }

    // Fewest changes to cut s from start into this many pieces, trying every place to end the first one.
    int fewest(int start, int pieces) {
        if (pieces <= 1) return piecePrice(s.substr(start));
        int best = INF;
        // Every piece takes two letters or more, so leave two for each piece still to come.
        for (int end = start + 2; end <= n - 2 * (pieces - 1); end++) {
            string piece = s.substr(start, end - start);
            int price = piecePrice(piece);
            int rest = fewest(end, pieces - 1);
            int total = price + rest;
            best = min(best, total);
        }
        return best;
    }

public:
    int minimumChanges(string s, int k) {
        this->s = s;
        n = s.size();
        return fewest(0, k);
    }
};
