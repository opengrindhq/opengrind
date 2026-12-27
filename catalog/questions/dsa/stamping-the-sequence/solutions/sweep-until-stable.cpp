#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> movesToStamp(string stamp, string target) {
        int m = stamp.size(), n = target.size();
        int starts = n - m + 1;  // how many places the stamp can go
        vector<int> undone;
        string board = target;
        bool changed = true;
        while (changed) {
            changed = false;
            for (int s = 0; s < starts; s++) {
                // A question mark fits any letter of the stamp.
                bool fits = true, blank = true;
                for (int j = 0; j < m; j++) {
                    char c = board[s + j];
                    if (c == '?') continue;
                    blank = false;
                    if (c != stamp[j]) {
                        fits = false;
                        break;
                    }
                }
                if (fits && !blank) {
                    undone.push_back(s);
                    fill(board.begin() + s, board.begin() + s + m, '?');
                    changed = true;
                }
            }
        }
        for (char c : board) {
            if (c != '?') return {};
        }
        reverse(undone.begin(), undone.end());
        return undone;
    }
};
