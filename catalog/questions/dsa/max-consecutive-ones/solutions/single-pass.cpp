#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxConsecutiveOnes(vector<int>& nums) {
        int best = 0, run = 0;
        for (int value : nums) {
            if (value == 1) {
                run++;
                best = max(best, run);
            } else {
                run = 0;
            }
        }
        return best;
    }
};
