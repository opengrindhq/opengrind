#include <string>
using namespace std;

class Solution {
public:
    int countPoints(string rings) {
        int seen[10] = {0};
        for (size_t i = 0; i < rings.size(); i += 2) {
            char color = rings[i];
            int rod = rings[i + 1] - '0';
            int bit = color == 'R' ? 1 : (color == 'G' ? 2 : 4);
            seen[rod] |= bit;
        }
        // A record of 7 is 1 + 2 + 4: the rod has all three colors.
        int full = 0;
        for (int record : seen) {
            if (record == 7) full++;
        }
        return full;
    }
};
