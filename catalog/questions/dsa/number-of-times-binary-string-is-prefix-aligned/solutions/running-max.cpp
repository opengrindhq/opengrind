#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numTimesAllBlue(vector<int>& flips) {
        int highest = 0, count = 0;
        for (int step = 1; step <= (int)flips.size(); step++) {
            int position = flips[step - 1];
            highest = max(highest, position);
            // The first `step` bits are all on exactly when the largest position is `step`.
            if (highest == step) count++;
        }
        return count;
    }
};
