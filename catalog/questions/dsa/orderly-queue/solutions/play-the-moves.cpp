#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string orderlyQueue(string s, int k) {
        int n = s.size();
        if (k == 1) {
            // Only the first letter may move, so n - 1 moves show every string there is.
            string best = s;
            for (int turn = 1; turn < n; turn++) {
                s = s.substr(1) + s[0];
                best = min(best, s);
            }
            return best;
        }
        for (int roundNo = 1; roundNo < n; roundNo++) {
            for (int move = 1; move <= n; move++) {
                // Send the smaller of the front two, so the larger stays in front. The last move sends that one too.
                int spot = move < n && s[1] < s[0] ? 1 : 0;
                char sent = s[spot];
                s = s.substr(0, spot) + s.substr(spot + 1) + sent;
            }
        }
        return s;
    }
};
