#include <vector>
using namespace std;

class Solution {
public:
    int maxXorAfterClearing(vector<int>& nums) {
        int best = 0;
        for (int value : nums) {
            best |= value;
        }
        return best;
    }
};
