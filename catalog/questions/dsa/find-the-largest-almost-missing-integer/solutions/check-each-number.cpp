#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestInteger(vector<int>& nums, int k) {
        int best = -1;
        for (int x : nums) {
            // Look through every window for x. A window holding several copies still counts once.
            int windows = 0;
            for (int start = 0; start + k <= (int)nums.size(); start++) {
                auto from = nums.begin() + start;
                if (find(from, from + k, x) != from + k) windows++;
            }
            if (windows == 1 && x > best) best = x;
        }
        return best;
    }
};
