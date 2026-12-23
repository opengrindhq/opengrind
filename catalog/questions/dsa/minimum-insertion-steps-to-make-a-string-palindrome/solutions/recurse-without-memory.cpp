#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minInsertions(string s) {
        return cost(s);
    }

private:
    int cost(const string& piece) {
        // An empty piece or a single letter already reads the same both ways.
        if (piece.size() <= 1) return 0;
        char first = piece.front(), last = piece.back();
        if (first == last) {
            // The two ends are partners, so both are dealt with for free.
            int inside = cost(piece.substr(1, piece.size() - 2));
            return inside;
        }
        // A copy of the first letter goes at the end.
        int tail = cost(piece.substr(1));
        // Or a copy of the last letter goes at the front.
        int head = cost(piece.substr(0, piece.size() - 1));
        return 1 + min(tail, head);
    }
};
