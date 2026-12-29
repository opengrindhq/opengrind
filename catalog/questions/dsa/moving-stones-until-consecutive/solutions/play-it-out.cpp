#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numMovesStones(int a, int b, int c) {
        int v[3] = {a, b, c};
        sort(v, v + 3);
        int x = v[0], y = v[1], z = v[2];

        // Most moves: an outer stone steps in by one spot at a time.
        int low = x, high = z;
        int most = 0;
        int free = high - low - 2;
        while (free > 0) {
            if (high - y > 1) {
                high -= 1;
            } else {
                low += 1;
            }
            free = high - low - 2;
            most += 1;
        }

        // Fewest moves: try every first move. If none ends the game, two moves always can.
        int least = z - x == 2 ? 0 : 2;
        for (int lifted : {x, z}) {
            for (int lands = x + 1; lands < z; lands++) {
                if (lands == y) continue;
                int left = lifted == x ? y : x;
                int right = lifted == z ? y : z;
                int first = min(left, lands);
                int last = max(right, lands);
                int apart = last - first;
                if (apart == 2) least = 1;
            }
        }
        return {least, most};
    }
};
