#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(int n) {
        // best[pile] is the fewest days for a pile of that size, filled in from the smallest pile up.
        vector<int> best(n + 1, 0);
        for (int pile = 1; pile <= n; pile++) {
            int half = pile / 2;
            int third = pile / 3;
            int extraHalf = pile % 2;   // 0 when the pile can be halved
            int extraThird = pile % 3;  // 0 when two thirds of the pile can be eaten
            int fewest = best[pile - 1] + 1;
            if (extraHalf == 0) fewest = min(fewest, best[half] + 1);
            if (extraThird == 0) fewest = min(fewest, best[third] + 1);
            best[pile] = fewest;
        }
        return best[n];
    }
};
