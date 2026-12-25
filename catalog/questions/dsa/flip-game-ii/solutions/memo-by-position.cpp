#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    bool canWin(string currentState) {
        memo.clear();
        return moverWins(currentState);
    }

private:
    unordered_map<string, bool> memo;

    bool moverWins(const string& state) {
        auto seen = memo.find(state);
        if (seen != memo.end()) return seen->second;
        bool result = false;
        for (size_t i = 0; i + 1 < state.size(); i++) {
            if (state[i] == '+' && state[i + 1] == '+') {
                string after = state.substr(0, i) + "--" + state.substr(i + 2);
                bool otherWins = moverWins(after);
                if (!otherWins) {
                    result = true;
                    break;
                }
            }
        }
        memo[state] = result;
        return result;
    }
};
