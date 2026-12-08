#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int maxDistance(string s, int k) {
        int x = 0, y = 0;
        int best = 0;
        int steps = 0;
        for (char move : s) {
            steps++;
            if (move == 'N') y++;
            else if (move == 'S') y--;
            else if (move == 'E') x++;
            else x--;
            // Each change adds at most 2 to the distance, and only as many changes as there are moves.
            best = max(best, min(steps, abs(x) + abs(y) + 2 * k));
        }
        return best;
    }
};
