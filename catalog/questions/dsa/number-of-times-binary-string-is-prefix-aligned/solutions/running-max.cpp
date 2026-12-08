#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numTimesAllBlue(vector<int>& flips) {
        int highest = 0, count = 0;
        for (int step = 1; step <= (int)flips.size(); step++) {
            highest = max(highest, flips[step - 1]);
            if (highest == step) count++;
        }
        return count;
    }
};
