#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findClosestNumber(vector<int>& nums) {
        int best = nums[0];
        for (int x : nums) {
            int distance = abs(x);
            int smallest = abs(best);
            if (distance < smallest || (distance == smallest && x > best)) best = x;
        }
        return best;
    }
};
