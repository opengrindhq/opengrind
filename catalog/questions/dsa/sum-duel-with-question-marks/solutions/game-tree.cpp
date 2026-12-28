#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    bool sumGame(string num) {
        half = num.size() / 2;
        total = countMarks(num);
        solved.clear();
        return aliceWins(num);
    }

private:
    int half = 0;
    int total = 0;
    unordered_map<string, bool> solved;

    int countMarks(const string& state) {
        return count(state.begin(), state.end(), '?');
    }

    bool sumsDiffer(const string& state) {
        int gap = 0;
        for (int i = 0; i < (int)state.size(); i++) {
            int digit = state[i] - '0';
            gap += i < half ? digit : -digit;
        }
        return gap != 0;
    }

    bool aliceWins(const string& state) {
        int marks = countMarks(state);
        if (marks == 0) return sumsDiffer(state);
        auto known = solved.find(state);
        if (known != solved.end()) return known->second;
        bool aliceTurn = (total - marks) % 2 == 0;
        bool best = !aliceTurn;
        for (int spot = 0; spot < (int)state.size() && best != aliceTurn; spot++) {
            if (state[spot] != '?') continue;
            for (int digit = 0; digit < 10; digit++) {
                string after = state;
                after[spot] = '0' + digit;
                bool wins = aliceWins(after);
                if (wins == aliceTurn) {
                    best = wins;
                    break;
                }
            }
        }
        solved[state] = best;
        return best;
    }
};
