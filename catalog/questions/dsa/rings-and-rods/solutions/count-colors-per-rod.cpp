#include <string>
using namespace std;

class Solution {
public:
    int countPoints(string rings) {
        int seen[10] = {0};
        for (size_t i = 0; i < rings.size(); i += 2) {
            char color = rings[i];
            int bit = color == 'R' ? 1 : (color == 'G' ? 2 : 4);
            seen[rings[i + 1] - '0'] |= bit;
        }
        // A rod with all three colors has all three bits set: 1 | 2 | 4 = 7.
        int full = 0;
        for (int mask : seen) {
            if (mask == 7) full++;
        }
        return full;
    }
};
