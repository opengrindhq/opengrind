#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
    string moves;
    vector<string> taken;  // the direction of each step on the walk being tried

    int walk(int step, int position) {
        if (step == (int)moves.size()) {
            int distance = abs(position);
            return distance;
        }
        string choices = moves[step] == '_' ? "LR" : string(1, moves[step]);
        int best = 0;
        for (char choice : choices) {
            taken[step] = string(1, choice);
            int shift = choice == 'R' ? 1 : -1;
            best = max(best, walk(step + 1, position + shift));
        }
        taken[step] = "";
        return best;
    }

public:
    int furthestDistanceFromOrigin(string moves) {
        this->moves = moves;
        taken.assign(moves.size(), "");
        return walk(0, 0);
    }
};
