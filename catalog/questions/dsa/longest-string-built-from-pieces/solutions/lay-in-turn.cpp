#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestBuiltString(int x, int y, int z) {
        int aa = x, bb = y, ab = z;  // pieces left of each kind
        vector<string> laid;
        string last = "";
        while (true) {
            string piece = "";
            if (last == "AA") {
                // Only BB can follow AA.
                if (bb > 0) piece = "BB";
            } else if (last.empty() && y > x) {
                // BB can only be first or follow an AA, so a spare BB goes first.
                piece = "BB";
            } else if (ab > 0) {
                piece = "AB";
            } else if (aa > 0) {
                piece = "AA";
            }
            if (piece.empty()) break;
            if (piece == "AA") aa--;
            else if (piece == "BB") bb--;
            else ab--;
            laid.push_back(piece);
            last = piece;
        }
        return 2 * (int)laid.size();
    }
};
