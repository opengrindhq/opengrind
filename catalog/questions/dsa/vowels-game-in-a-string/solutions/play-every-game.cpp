#include <string>
using namespace std;

class Solution {
public:
    bool doesAliceWin(string s) {
        return winner(s, "Alice") == "Alice";
    }

private:
    // Who wins with `rest` left and `mover` to move, when both play as well as they can.
    string winner(const string& rest, const string& mover) {
        string other = mover == "Alice" ? "Bob" : "Alice";
        int parity = mover == "Alice" ? 1 : 0;
        for (size_t start = 0; start < rest.size(); start++) {
            int held = 0;  // vowels in rest[start..end]
            for (size_t end = start; end < rest.size(); end++) {
                if (string("aeiou").find(rest[end]) != string::npos) held++;
                if (held % 2 == parity) {
                    string after = rest.substr(0, start) + rest.substr(end + 1);
                    if (winner(after, other) == mover) return mover;
                }
            }
        }
        return other;
    }
};
