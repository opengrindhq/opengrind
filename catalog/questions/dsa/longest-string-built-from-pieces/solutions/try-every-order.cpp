#include <algorithm>
#include <string>
using namespace std;

class Solution {
    // The most pieces that can still be added after `last`, with these many of each kind left.
    int mostPieces(int aa, int bb, int ab, const string& last) {
        int left = aa + bb + ab;
        if (left == 0) return 0; // Every piece is used, so nothing can be added.
        int most = 0;
        if (last == "AA") {
            // The string ends in A A, so only BB can follow.
            if (bb > 0) most = 1 + mostPieces(aa, bb - 1, ab, "BB");
            return most;
        }
        // The string is empty or ends in B, so AA and AB both fit.
        if (aa > 0) most = max(most, 1 + mostPieces(aa - 1, bb, ab, "AA"));
        if (ab > 0) most = max(most, 1 + mostPieces(aa, bb, ab - 1, "AB"));
        // BB fits here only as the very first piece.
        if (last.empty() && bb > 0) most = max(most, 1 + mostPieces(aa, bb - 1, ab, "BB"));
        return most;
    }

public:
    int longestBuiltString(int x, int y, int z) {
        return 2 * mostPieces(x, y, z, "");
    }
};
