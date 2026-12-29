#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool canConvertString(string s, string t, int k) {
        if (s.size() != t.size()) return false;
        unordered_set<int> used;  // the move numbers already handed out
        for (size_t i = 0; i < s.size(); i++) {
            int d = (t[i] - s[i] + 26) % 26;
            if (d == 0) continue;
            int lap = 0;  // how many times we have gone 26 moves further on
            int move = d;
            while (used.count(move)) {
                lap++;
                move = d + 26 * lap;
            }
            if (move > k) return false;
            used.insert(move);
        }
        return true;
    }
};
