#include <cmath>
#include <vector>

class Solution {
public:
    int numberOfCuts(int n) {
        if (n == 1) {
            return 0;
        }
        double halfTurn = n / 2.0;  // how many marks along the rim lie in half a turn
        std::vector<bool> reached(n, false);
        int cuts = 0;
        for (int mark = 0; mark < n; mark++) {
            if (reached[mark]) {
                continue;
            }
            cuts++;
            reached[mark] = true;
            double far = std::fmod(mark + halfTurn, n);  // where this cut comes out if it runs straight across
            if (far == (int)far) {
                reached[(int)far] = true;
            }
        }
        return cuts;
    }
};
