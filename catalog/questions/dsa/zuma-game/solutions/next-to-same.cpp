#include <algorithm>
#include <map>
#include <string>
using namespace std;

class Solution {
    static const int IMPOSSIBLE = 1000000;
    map<string, int> memo;

    static string collapse(string row) {
        bool removed = true;
        while (removed) {
            removed = false;
            size_t i = 0;
            while (i < row.size()) {
                size_t j = i;
                while (j < row.size() && row[j] == row[i]) j++;
                if (j - i >= 3) {
                    row.erase(i, j - i);
                    removed = true;
                    break;
                }
                i = j;
            }
        }
        return row;
    }

    int solve(const string& row, const string& rest) {
        if (row.empty()) return 0;
        if (rest.empty()) return IMPOSSIBLE;
        string key = row + "|" + rest;
        auto it = memo.find(key);
        if (it != memo.end()) return it->second;
        int best = IMPOSSIBLE;
        for (size_t k = 0; k < rest.size(); k++) {
            if (k > 0 && rest[k] == rest[k - 1]) continue;
            char ball = rest[k];
            string left = rest.substr(0, k) + rest.substr(k + 1);
            for (size_t pos = 0; pos <= row.size(); pos++) {
                string placed = row.substr(0, pos) + ball + row.substr(pos);
                bool onLeft = pos > 0 && row[pos - 1] == ball;
                bool onRight = pos < row.size() && row[pos] == ball;
                bool touches = onLeft || onRight;
                bool splitsPair = pos > 0 && pos < row.size() && row[pos - 1] == row[pos];
                if (!touches && !splitsPair) continue;  // the ball would join nothing and hold nothing apart
                string after = collapse(placed);
                int below = solve(after, left);
                int turns = 1 + below;
                best = min(best, turns);
            }
        }
        memo[key] = best;
        return best;
    }

public:
    int findMinStep(string board, string hand) {
        sort(hand.begin(), hand.end());
        int result = solve(collapse(board), hand);
        return result >= IMPOSSIBLE ? -1 : result;
    }
};
