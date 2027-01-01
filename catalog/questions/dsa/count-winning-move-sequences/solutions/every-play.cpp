#include <string>
using namespace std;

class Solution {
public:
    int countWinningSequences(string s) {
        return play(s, 0, -1, 0);
    }

private:
    static const int MOD = 1000000007;

    // How many ways to play rounds i, i + 1, ... end with Bob ahead.
    static int play(const string& s, int i, int last, int lead) {
        if (i == (int)s.size()) return lead > 0 ? 1 : 0;
        long long wins = 0;
        for (int move = 0; move < 3; move++)
            if (move != last) wins += play(s, i + 1, move, lead + gain(move, code(s[i])));
        return (int)(wins % MOD);
    }

    // Each move beats the one before it, going round.
    static int code(char c) { return c == 'F' ? 0 : (c == 'W' ? 1 : 2); }
    static int gain(int bob, int alice) {
        int d = (bob - alice + 3) % 3;
        return d == 1 ? 1 : (d == 2 ? -1 : 0);
    }
};
