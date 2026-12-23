#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minCut(string s) {
        int cuts = pieces(s, 0) - 1;  // a cut falls between two pieces, so there is one fewer
        return cuts;
    }

private:
    // Fewest palindromes that s from `start` on can be cut into, trying every one that could come first.
    int pieces(const string& s, int start) {
        int n = s.size();
        if (start == n) {
            return 0;
        }
        int best = n;
        for (int end = start + 1; end <= n; end++) {
            string piece = s.substr(start, end - start);
            if (piece == string(piece.rbegin(), piece.rend())) {
                int rest = pieces(s, end);
                int count = 1 + rest;
                best = min(best, count);
            }
        }
        return best;
    }
};
