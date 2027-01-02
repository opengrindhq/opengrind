#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int maxDisplacement(string commands, int flips) {
        taken = "";
        best = 0;
        walk(commands, 0, 0, flips);
        return best;
    }

private:
    string taken;
    int best = 0;

    void walk(const string& commands, int i, int position, int flipsLeft) {
        int n = (int)commands.size();
        if (i == n) {
            int distance = abs(position);
            best = max(best, distance);
            return;
        }
        int after = n - i - 1;
        for (const string choice : {"flip", "keep"}) {
            int owed = choice == "flip" ? flipsLeft - 1 : flipsLeft;
            if (owed < 0 || owed > after) continue;
            bool forward = (commands[i] == 'S') == (choice == "keep");
            taken.push_back(forward ? 'S' : 'R');
            walk(commands, i + 1, position + (forward ? 1 : -1), owed);
            taken.pop_back();
        }
    }
};
