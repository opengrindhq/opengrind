#include <string>
using namespace std;

class Solution {
public:
    bool canWin(string currentState) {
        return moverWins(currentState);
    }

private:
    bool moverWins(const string& state) {
        for (size_t i = 0; i + 1 < state.size(); i++) {
            if (state[i] == '+' && state[i + 1] == '+') {
                string after = state.substr(0, i) + "--" + state.substr(i + 2);
                bool otherWins = moverWins(after);
                if (!otherWins) return true;
            }
        }
        return false;
    }
};
