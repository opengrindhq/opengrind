#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxConsecutive(int bottom, int top, vector<int>& special) {
        unordered_set<int> specialSet(special.begin(), special.end());
        int best = 0, run = 0;
        for (int floor = bottom; floor <= top; floor++) {
            if (specialSet.count(floor)) {
                run = 0;
            } else {
                run += 1;
                best = max(best, run);
            }
        }
        return best;
    }
};
